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
    public static class ReportRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/reports/{page:page=1}", async ([FromRoute] string boardId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetReports.GetReportsQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Administration/ReportsPage.cshtml");
            })
            .WithName("Board.Administration.View.Reports")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/report/{reportId:reportId}/delete", async ([FromRoute] string boardId, [FromRoute] Guid reportId, [FromForm] WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteReport.DeleteReportCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || reportId != command.ReportId)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("Board.Administration.View.Reports", new { boardId = boardId });
            })
            .WithName("Board.Administration.View.ReportDelete")
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
