using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Presentation.View.Queries.GetOverview;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Presentation
{
    public static class MainRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemPresentation)
                .AddViewExceptionFilter()
                .AddOnlineCounterFilter();

            routeGroup.MapGet("/", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var query = new GetOverviewQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemPresentationViewErrorAsync(result.Error);
                }

                return new RazorViewResult("/Views/Pages/System/Presentation/OverviewPage.cshtml");
            })
            .WithName("System.Presentation.View.Overview");
        }
    }
}
