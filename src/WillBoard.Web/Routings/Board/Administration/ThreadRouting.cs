using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.CopyThread;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateThreadBumpLock;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateThreadExcessive;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateThreadPin;
using WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateThreadReplyLock;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCopyThread;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadBumpLock;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadExcessive;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadPin;
using WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadReplyLock;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class ThreadRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/thread")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/{postId:postId}/reply-lock", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateThreadReplyLockQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/ThreadReplyLockPage.cshtml");
            })
            .WithName("Board.Administration.View.ThreadReplyLock")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/reply-lock", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] UpdateThreadReplyLockCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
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

            routeGroup.MapGet("/{postId:postId}/bump-lock", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateThreadBumpLockQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/ThreadBumpLockPage.cshtml");
            })
            .WithName("Board.Administration.View.ThreadBumpLock")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/bump-lock", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] UpdateThreadBumpLockCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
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

            routeGroup.MapGet("/{postId:postId}/excessive", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateThreadExcessiveQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/ThreadExcessivePage.cshtml");
            })
            .WithName("Board.Administration.View.ThreadExcessive")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/excessive", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] UpdateThreadExcessiveCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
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

            routeGroup.MapGet("/{postId:postId}/pin", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateThreadPinQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/ThreadPinPage.cshtml");
            })
            .WithName("Board.Administration.View.ThreadPin")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/pin", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] UpdateThreadPinCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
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

            routeGroup.MapGet("/{postId:postId}/copy", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCopyThreadQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/Board/Administration/ThreadCopyPage.cshtml");
            })
            .WithName("Board.Administration.View.ThreadCopy")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/{postId:postId}/copy", async ([FromRoute] string boardId, [FromRoute] int postId, [FromForm] CopyThreadCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (boardId != command.BoardId || postId != command.PostId)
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
