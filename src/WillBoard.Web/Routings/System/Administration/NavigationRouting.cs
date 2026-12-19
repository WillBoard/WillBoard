using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateNavigation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteNavigation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateNavigation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateNavigation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteNavigation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetNavigations;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateNavigation;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class NavigationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/navigations", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetNavigationsQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/NavigationsPage.cshtml");
            })
            .WithName("System.Administration.View.Navigations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/navigation/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateNavigationQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/NavigationCreatePage.cshtml");
            })
            .WithName("System.Administration.View.NavigationCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/navigation/create", async ([FromForm] CreateNavigationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Navigations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/navigation/{navigationId:navigationId}/update", async ([FromRoute] Guid navigationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateNavigationQueryHandlerRequest()
                {
                    NavigationId = navigationId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/NavigationUpdatePage.cshtml");
            })
            .WithName("System.Administration.View.NavigationUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/navigation/{navigationId:navigationId}/update", async ([FromRoute] Guid navigationId, [FromForm] UpdateNavigationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (navigationId != command.NavigationId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Navigations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/navigation/{navigationId:navigationId}/delete", async ([FromRoute] Guid navigationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteNavigationQueryHandlerRequest()
                {
                    NavigationId = navigationId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/NavigationDeletePage.cshtml");
            })
            .WithName("System.Administration.View.NavigationDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/navigation/{navigationId:navigationId}/delete", async ([FromRoute] Guid navigationId, [FromForm] DeleteNavigationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (navigationId != command.NavigationId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Navigations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
