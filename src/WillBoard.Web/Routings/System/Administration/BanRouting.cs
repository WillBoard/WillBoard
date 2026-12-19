using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateBan;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteBan;
using WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateBan;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetBans;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBan;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteBan;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateBan;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class BanRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/bans/{page:page=1}", async ([FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetBansQueryHandlerRequest()
                {
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BansPage.cshtml");
            })
            .WithName("System.Administration.View.Bans")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/ban/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager, [FromQuery] IpVersion ipVersion = IpVersion.None, [FromQuery] string ipNumber = "") =>
            {
                var query = new GetCreateBanQueryHandlerRequest()
                {
                    IpVersion = ipVersion,
                    IpNumber = ipNumber
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BanCreatePage.cshtml");
            })
            .WithName("System.Administration.View.BanCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/create", async ([FromForm] CreateBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Bans");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/ban/{banId:banId}/update", async ([FromRoute] Guid banId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateBanQueryHandlerRequest()
                {
                    BanId = banId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BanUpdatePage.cshtml");
            })
            .WithName("System.Administration.View.BanUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/{banId:banId}/update", async ([FromRoute] Guid banId, [FromForm] UpdateBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (banId != command.BanId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Bans");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/ban/{banId:banId}/delete", async ([FromRoute] Guid banId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteBanQueryHandlerRequest()
                {
                    BanId = banId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/BanDeletePage.cshtml");
            })
            .WithName("System.Administration.View.BanDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/ban/{banId:banId}/delete", async ([FromRoute] Guid banId, [FromForm] DeleteBanCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (banId != command.BanId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Bans");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
