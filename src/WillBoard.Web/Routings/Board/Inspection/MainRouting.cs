using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetCatalog;
using WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetClassic;
using WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetClassicThread;
using WillBoard.Application.Handlers.Board.Inspection.View.Queries.GetSearch;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Inspection
{
    public static class MainRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardInspection)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/{page:page=1}", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager, [FromRoute] int page = 1) =>
            {
                var query = new GetClassicQueryHandlerRequest()
                {
                    BoardId = boardId,
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Inspection/ClassicPage.cshtml");
            })
            .WithName("Board.Inspection.View.Classic")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/thread/{threadId:threadId}/{last:last?}", async ([FromRoute] string boardId, [FromRoute] int threadId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager, [FromRoute] int last = 0) =>
            {
                var query = new GetClassicThreadQueryHandlerRequest()
                {
                    BoardId = boardId,
                    ThreadId = threadId,
                    Last = last
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Inspection/ClassicThreadPage.cshtml");
            })
            .WithName("Board.Inspection.View.ClassicThread")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/catalog", async ([FromRoute] string boardId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCatalogQueryHandlerRequest()
                {
                    BoardId = boardId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Inspection/CatalogPage.cshtml");
            })
            .WithName("Board.Inspection.View.Catalog")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/search", async ([FromRoute] string boardId, [FromQuery] string message, [FromQuery] string postId, [FromQuery] string threadId, [FromQuery] string file, [FromQuery] string type, [FromQuery] string order, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetSearchQueryHandlerRequest()
                {
                    BoardId = boardId,
                    Message = message,
                    PostId = postId.ToNullableInt(),
                    ThreadId = threadId.ToNullableInt(),
                    File = file,
                    Type = type,
                    Order = order,
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Inspection/SearchPage.cshtml");
            })
            .WithName("Board.Inspection.View.Search")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);
        }
    }
}
