using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCatalog;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassic;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassicThread;
using WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetSearch;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class MainRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddViewExceptionFilter()
                .AddOnlineCounterFilter();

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
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/ClassicPage.cshtml");
            })
            .WithName("Board.Presentation.View.Classic")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/thread/{threadId:threadId}/{last:last?}", async ([FromRoute] string boardId, [FromRoute] int threadId, [FromRoute] int? last, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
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
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/ClassicThreadPage.cshtml");
            })
            .WithName("Board.Presentation.View.ClassicThread")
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
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/CatalogPage.cshtml");
            })
            .WithName("Board.Presentation.View.Catalog")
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
                    return await errorService.BoardPresentationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Presentation/SearchPage.cshtml");
            })
            .WithName("Board.Presentation.View.Search")
            .AddViewBoardFilter()
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/password", async ([FromRoute] string boardId, [FromForm] string password, [FromServices] IBoardCache boardCache, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                var board = await boardCache.GetAsync(boardId);

                if (board == null || board.Availability == false)
                {
                    return await errorService.BoardPresentationViewErrorAsync(new InternalError(404, TranslationKey.ErrorNotFound));
                }

                if (board.Accessibility == BoardAccessibility.Password && password == board.AccessibilityPassword)
                {
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true,
                        SameSite = SameSiteMode.Lax,
                        Secure = httpContext.Request.IsHttps,
                        IsEssential = true
                    };

                    httpContext.Response.Cookies.Append(BoardAccessService.GetPasswordCookieName(board.BoardId), board.AccessibilityPassword, cookieOptions);
                }

                return Results.RedirectToRoute("Board.Presentation.View.Classic", new { boardId = board.BoardId });
            })
            .WithName("Board.Presentation.View.AccessibilityPassword")
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();
        }
    }
}
