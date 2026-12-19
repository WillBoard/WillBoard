using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateTranslation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteTranslation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateTranslation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateTranslation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteTranslation;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetTranslations;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateTranslation;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class TranslationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/translations", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetTranslationsQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/TranslationsPage.cshtml");
            })
            .WithName("System.Administration.View.Translations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/translation/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateTranslationQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/TranslationCreatePage.cshtml");
            })
            .WithName("System.Administration.View.TranslationCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/translation/create", async ([FromForm] CreateTranslationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Translations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/translation/{language:translationLanguage}/{key:translationKey}/update", async ([FromRoute] string language, [FromRoute] string key, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateTranslationQueryHandlerRequest()
                {
                    Language = language,
                    Key = key
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/TranslationUpdatePage.cshtml");
            })
            .WithName("System.Administration.View.TranslationUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/translation/{language:translationLanguage}/{key:translationKey}/update", async ([FromRoute] string language, [FromRoute] string key, [FromForm] UpdateTranslationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (language != command.Language || key != command.Key)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Translations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/translation/{language:translationLanguage}/{key:translationKey}/delete", async ([FromRoute] string language, [FromRoute] string key, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteTranslationQueryHandlerRequest()
                {
                    Language = language,
                    Key = key
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/TranslationDeletePage.cshtml");
            })
            .WithName("System.Administration.View.TranslationDelete")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/translation/{language:translationLanguage}/{key:translationKey}/delete", async ([FromRoute] string language, [FromRoute] string key, [FromForm] DeleteTranslationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (language != command.Language || key != command.Key)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Translations");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
