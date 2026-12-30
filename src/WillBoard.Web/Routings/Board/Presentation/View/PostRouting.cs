using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePost;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePostFile;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetDeletePost;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Models.RequestModels;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation.View
{
    public static class PostRouting
    {
        public static void Register(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .AddOnlineCounterFilter();

            routeGroup.MapPost("/post", async ([FromRoute] string boardId, [FromForm] CreatePostRequestModel requestModel, [FromServices] IMediator mediator, [FromServices] BoardManager boardManager, [FromServices] LinkGenerator linkGenerator, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                if (boardId != requestModel.BoardId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var command = requestModel.ToCommand();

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

                if (result.Success == false)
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

                if (result.Success == false)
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

                if (result.Success == false)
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

                if (result.Success == false)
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
