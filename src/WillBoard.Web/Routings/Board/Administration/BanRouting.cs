using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class BanRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/bans/{page:page=1}", async ([FromRoute] string boardId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBans.GetBansQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Administration/BansPage.cshtml");
            })
            .WithName("Board.Administration.View.Bans")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/ban/create", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager, [FromQuery] IpVersion ipVersion = IpVersion.None, [FromQuery] string ipNumber = "") =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateBan.GetCreateBanQueryHandlerRequest()
                {
                    BoardId = boardId,
                    IpVersion = ipVersion,
                    IpNumber = ipNumber
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/BanCreatePage.cshtml");
            })
            .WithName("Board.Administration.View.BanCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/create", async ([FromRoute] string boardId, [FromForm] WillBoard.Application.Handlers.Board.Administration.View.Commands.CreateBan.CreateBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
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

                return Results.RedirectToRoute("Board.Administration.View.Bans", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/ban/{banId:banId}/update", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBan.GetUpdateBanQueryHandlerRequest()
                {
                    BoardId = boardId,
                    BanId = banId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/BanUpdatePage.cshtml");
            })
            .WithName("Board.Administration.View.BanUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/{banId:banId}/update", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromForm] WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateBan.UpdateBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || banId != command.BanId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Bans", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/ban/{banId:banId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBan.GetDeleteBanQueryHandlerRequest()
                {
                    BoardId = boardId,
                    BanId = banId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/BanDeletePage.cshtml");
            })
            .WithName("Board.Administration.View.BanDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/{banId:banId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid banId, [FromForm] WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteBan.DeleteBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || banId != command.BanId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Bans", new { BoardId = boardId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
