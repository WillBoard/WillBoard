using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteBoard;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateBoard;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBoard;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBoard;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class BoardRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/update", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateBoardQueryHandlerRequest()
                {
                    BoardId = boardId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/UpdatePage.cshtml");
            })
            .WithName("Board.Administration.View.Update")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/update", async ([FromRoute] string boardId, [FromForm] UpdateBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Boards");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/delete", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteBoardQueryHandlerRequest()
                {
                    BoardId = boardId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/DeletePage.cshtml");
            })
            .WithName("Board.Administration.View.Delete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/delete", async ([FromRoute] string boardId, [FromForm] DeleteBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Boards");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
