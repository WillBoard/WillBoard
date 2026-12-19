using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateConfiguration;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteConfiguration;
using WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateConfiguration;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetConfigurations;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateConfiguration;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteConfiguration;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateConfiguration;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class ConfigurationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/configurations", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetConfigurationsQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/ConfigurationsPage.cshtml");
            })
            .WithName("System.Administration.View.Configurations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/configuration/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateConfigurationQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/ConfigurationCreatePage.cshtml");
            })
            .WithName("System.Administration.View.ConfigurationCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/configuration/create", async ([FromForm] CreateConfigurationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Configurations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/configuration/{key:configurationKey}/update", async ([FromRoute] string key, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateConfigurationQueryHandlerRequest()
                {
                    Key = key
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/ConfigurationUpdatePage.cshtml");
            })
            .WithName("System.Administration.View.ConfigurationUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/configuration/{key:configurationKey}/update", async ([FromRoute] string key, [FromForm] UpdateConfigurationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (key != command.Key)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Configurations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/configuration/{key:configurationKey}/delete", async ([FromRoute] string key, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteConfigurationQueryHandlerRequest()
                {
                    Key = key
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/ConfigurationDeletePage.cshtml");
            })
            .WithName("System.Administration.View.ConfigurationDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/configuration/{key:configurationKey}/delete", async ([FromRoute] string key, [FromForm] DeleteConfigurationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (key != command.Key)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Configurations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
