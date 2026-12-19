using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteAuthorization;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateAuthorization;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetAuthorizations;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteAuthorization;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateAuthorization;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class AuthorizationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/authorizations/{page:page=1}", async ([FromRoute] string boardId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetAuthorizationsQueryHandlerRequest()
                {
                    BoardId = boardId,
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/AuthorizationsPage.cshtml");
            })
            .WithName("Board.Administration.View.Authorizations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/authorization/{authorizationId:authorizationId}/update", async ([FromRoute] string boardId, [FromRoute] Guid authorizationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateAuthorizationQueryHandlerRequest()
                {
                    BoardId = boardId,
                    AuthorizationId = authorizationId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/AuthorizationUpdatePage.cshtml");
            })
            .WithName("Board.Administration.View.AuthorizationUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/authorization/{authorizationId:authorizationId}/update", async ([FromRoute] string boardId, [FromRoute] Guid authorizationId, [FromForm] UpdateAuthorizationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || authorizationId != command.AuthorizationId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Authorizations", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/authorization/{authorizationId:authorizationId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid authorizationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteAuthorizationQueryHandlerRequest()
                {
                    BoardId = boardId,
                    AuthorizationId = authorizationId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/AuthorizationDeletePage.cshtml");
            })
            .WithName("Board.Administration.View.AuthorizationDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/authorization/{authorizationId:authorizationId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid authorizationId, [FromForm] DeleteAuthorizationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || authorizationId != command.AuthorizationId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Authorizations", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
