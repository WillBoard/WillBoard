using System;
using System.Text;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetPost;
using WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetReplies;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePost;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.DeletePostFile;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Models.RequestModels;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation.Api
{
    public static class PostRouting
    {
        public static void Register(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder.MapGroup("");

            routeGroup.MapPost("/post", async ([FromRoute] string boardId, [FromForm] CreatePostRequestModel requestModel, [FromServices] IMediator mediator, [FromServices] BoardManager boardManager, [FromServices] ApiService apiService, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                if (boardId != requestModel.BoardId)
                {
                    return await errorService.BoardPresentationApiErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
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

                if (result.Success == false)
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

                if (result.Success == false)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModelCollection);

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

                if (result.Success == false)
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

                if (result.Success == false)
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
    }
}
