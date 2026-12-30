using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportBoard;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportSystem;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation.Api
{
    public static class ReportRouting
    {
        public static void Register(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder.MapGroup("/report");

            routeGroup.MapPost("/{postId:postId}/board", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] CreateReportBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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
            .WithName("Board.Presentation.Api.ReportBoard")
            .AddApiBoardFilter()
            .AddApiCsrfFilter()
            .DisableAntiforgery();

            routeGroup.MapPost("/{postId:postId}/system", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] CreateReportSystemCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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
            .WithName("Board.Presentation.Api.ReportSystem")
            .AddApiBoardFilter()
            .AddApiCsrfFilter()
            .DisableAntiforgery();
        }
    }
}
