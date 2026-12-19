using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteReport;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetReports;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class ReportRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/reports/{page:page=1}", async ([FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetReportsQueryHandlerRequest()
                {
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/ReportsPage.cshtml");
            })
            .WithName("System.Administration.View.Reports")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/report/{reportId:reportId}/delete", async ([FromRoute] Guid reportId, [FromForm] DeleteReportCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (reportId != command.ReportId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Reports");
            })
            .WithName("System.Administration.View.ReportDelete")
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
