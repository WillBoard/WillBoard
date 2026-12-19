using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.CreateInvitation;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteInvitation;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateInvitation;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetInvitations;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class InvitationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/invitations/{page:page=1}", async ([FromRoute] string boardId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetInvitationsQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Administration/InvitationsPage.cshtml");
            })
            .WithName("Board.Administration.View.Invitations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/invitation/create", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateInvitationQueryHandlerRequest()
                {
                    BoardId = boardId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/InvitationCreatePage.cshtml");
            })
            .WithName("Board.Administration.View.InvitationCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/invitation/create", async ([FromRoute] string boardId, [FromForm] CreateInvitationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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

                return Results.RedirectToRoute("Board.Administration.View.Invitations", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapPost("/invitation/{invitationId:invitationId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid invitationId, [FromForm] DeleteInvitationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || invitationId != command.InvitationId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Invitations", new { BoardId = boardId });
            })
            .WithName("Board.Administration.View.InvitationDelete")
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
