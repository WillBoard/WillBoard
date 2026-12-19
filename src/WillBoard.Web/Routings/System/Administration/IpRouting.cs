using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteIpPosts;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteIpPosts;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class IpRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/ip")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/{ipVersion:ipVersion}/{ipNumber:ipNumber}/delete-posts", async ([FromRoute] IpVersion ipVersion, [FromRoute] string ipNumber, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetDeleteIpPostsQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/System/Administration/IpDeletePostsPage.cshtml");
            })
            .WithName("System.Administration.View.IpDeletePosts")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{ipVersion:ipVersion}/{ipNumber:ipNumber}/delete-posts", async ([FromRoute] IpVersion ipVersion, [FromRoute] string ipNumber, [FromForm] DeleteIpPostsCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (ipVersion != command.IpVersion || ipNumber != command.IpNumber)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Boards");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
