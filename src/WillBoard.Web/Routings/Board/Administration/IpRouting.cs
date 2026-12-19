using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetIp;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class IpRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/ip")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/{ipVersion:ipVersion}/{ipNumber:ipNumber}", async ([FromRoute] string boardId, [FromRoute] IpVersion ipVersion, [FromRoute] string ipNumber, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetIpQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Administration/IpPage.cshtml");
            })
            .WithName("Board.Administration.View.Ip")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/{ipVersion:ipVersion}/{ipNumber:ipNumber}/delete-posts", async ([FromRoute] string boardId, [FromRoute] IpVersion ipVersion, [FromRoute] string ipNumber, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteIpPosts.GetDeleteIpPostsQueryHandlerRequest()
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

                return new RazorViewResult("/Views/Pages/Board/Administration/IpDeletePostsPage.cshtml");
            })
            .WithName("Board.Administration.View.IpDeletePosts")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{ipVersion:ipVersion}/{ipNumber:ipNumber}/delete-posts", async ([FromRoute] string boardId, [FromRoute] IpVersion ipVersion, [FromRoute] string ipNumber, [FromForm] WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteIpPosts.DeleteIpPostsCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || ipVersion != command.IpVersion || ipNumber != command.IpNumber)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Boards");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
