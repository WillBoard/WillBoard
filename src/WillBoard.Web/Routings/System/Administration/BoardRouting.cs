using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateBoard;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetBoards;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBoard;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class BoardRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/boards/{page:page=1}", async ([FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetBoardsQueryHandlerRequest()
                {
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BoardsPage.cshtml");
            })
            .WithName("System.Administration.View.Boards")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/board/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateBoardQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BoardCreatePage.cshtml");
            })
            .WithName("System.Administration.View.BoardCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/board/create", async ([FromForm] CreateBoardCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Boards", new { boardId = command.BoardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
