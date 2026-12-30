using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportBoard;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportSystem;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCreateReport;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation.View
{
    public static class ReportRouting
    {
        public static void Register(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/report")
                .AddOnlineCounterFilter();

            routeGroup.MapGet("/{postId:postId}", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateReportQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Presentation/ReportPage.cshtml");
            })
            .WithName("Board.Presentation.View.Report")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/board", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] CreateReportBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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
            .WithName("Board.Presentation.View.ReportBoard")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapPost("/{postId:postId}/system", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] CreateReportSystemCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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
            .WithName("Board.Presentation.View.ReportSystem")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
