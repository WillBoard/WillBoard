using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateBanAppealBoard;
using WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateBanAppealSystem;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetBans;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class BanRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/ban")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddViewExceptionFilter()
                .AddOnlineCounterFilter();

            routeGroup.MapGet("", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetBansQueryHandlerRequest()
                {
                    BoardId = boardId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/BanPage.cshtml");
            })
            .WithName("Board.Presentation.View.Ban")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{banId:banId}/appeal/board", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromForm] CreateBanAppealBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || banId != command.BanId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Presentation.View.Ban", new { boardId = boardId });
            })
            .WithName("Board.Presentation.View.BanAppealBoard")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapPost("/{banId:banId}/appeal/system", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromForm] CreateBanAppealSystemCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || banId != command.BanId)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Presentation.View.Ban", new { boardId = boardId });
            })
            .WithName("Board.Presentation.View.BanAppealSystem")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
