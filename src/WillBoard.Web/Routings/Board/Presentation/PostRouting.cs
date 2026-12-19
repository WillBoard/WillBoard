using System;
using System.Text;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetPost;
using WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetReplies;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreatePost;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePost;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePostFile;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetDeletePost;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class PostRouting
    {
        public static void RegisterApi(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddApiExceptionFilter();

            routeGroup.MapPost("/post", async ([FromRoute] string boardId, [FromForm] CreatePostCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] BoardManager boardManager, [FromServices] ApiService apiService, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                if (boardId != command.BoardId)
                {
                    return await errorService.BoardPresentationApiErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var userAgentHeader = httpContext.Request.Headers["User-Agent"].ToString();
                command.UserAgent = userAgentHeader.Substring(0, Math.Min(userAgentHeader.Length, 256));

                var board = boardManager.GetBoard();

                if (board.FieldVerificationType == VerificationType.ReCaptcha)
                {
                    command.VerificationValue = httpContext.Request.Form["g-recaptcha-response"].ToString();
                }

                if (board.FieldVerificationType == VerificationType.Turnstile)
                {
                    command.VerificationValue = httpContext.Request.Form["cf-turnstile-response"].ToString();
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.CreatePost")
            .AddApiBoardFilter()
            .AddApiCsrfFilter()
            .DisableAntiforgery();

            routeGroup.MapGet("/posts/{postId:postId}", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ApiService apiService, [FromServices] ErrorService errorService) =>
            {
                var query = new GetPostQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.GetPost")
            .AddApiBoardFilter();

            routeGroup.MapGet("/replies/{threadId:threadId}/{last:last?}", async ([FromRoute] string boardId, [FromRoute] int threadId, [FromRoute] int? last, [FromServices] IMediator mediator, [FromServices] ApiService apiService, [FromServices] ErrorService errorService) =>
            {
                var query = new GetRepliesQueryHandlerRequest()
                {
                    BoardId = boardId,
                    ThreadId = threadId,
                    Last = last
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.GetReplies")
            .AddApiBoardFilter();

            routeGroup.MapPost("/delete/{postId:postId}/post", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] DeletePostCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
                {
                    return await errorService.BoardPresentationApiErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                return Results.NoContent();
            })
            .WithName("Board.Presentation.Api.DeletePost")
            .AddApiBoardFilter()
            .AddApiCsrfFilter()
            .DisableAntiforgery();

            routeGroup.MapPost("/delete/{postId:postId}/file", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] DeletePostFileCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
                {
                    return await errorService.BoardPresentationApiErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                return Results.NoContent();
            })
            .WithName("Board.Presentation.Api.DeleteFile")
            .AddApiBoardFilter()
            .AddApiCsrfFilter()
            .DisableAntiforgery();
        }

        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddViewExceptionFilter()
                .AddOnlineCounterFilter();

            routeGroup.MapPost("/post", async ([FromRoute] string boardId, [FromForm] CreatePostCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] BoardManager boardManager, [FromServices] LinkGenerator linkGenerator, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                if (boardId != command.BoardId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var userAgentHeader = httpContext.Request.Headers["User-Agent"].ToString();
                command.UserAgent = userAgentHeader.Substring(0, Math.Min(userAgentHeader.Length, 256));

                var board = boardManager.GetBoard();

                if (board.FieldVerificationType == VerificationType.ReCaptcha)
                {
                    command.VerificationValue = httpContext.Request.Form["g-recaptcha-response"].ToString();
                }

                if (board.FieldVerificationType == VerificationType.Turnstile)
                {
                    command.VerificationValue = httpContext.Request.Form["cf-turnstile-response"].ToString();
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                var link = linkGenerator.GetPathToClassicThread(result.Value.DataModel.BoardId, result.Value.DataModel.ThreadId, result.Value.DataModel.PostId, AnchorType.Default);

                return Results.Redirect(link);
            })
            .WithName("Board.Presentation.View.CreatePost")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/delete/{postId:postId}", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeletePostQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/DeletePage.cshtml");
            })
            .WithName("Board.Presentation.View.Delete")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/delete/{postId:postId}/post", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] DeletePostCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Presentation.View.Classic", new { boardId = boardId });
            })
            .WithName("Board.Presentation.View.DeletePost")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapPost("/delete/{postId:postId}/file", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] DeletePostFileCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Presentation.View.Classic", new { boardId = boardId });
            })
            .WithName("Board.Presentation.View.DeleteFile")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
