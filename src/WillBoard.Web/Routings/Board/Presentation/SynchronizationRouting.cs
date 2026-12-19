using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class SynchronizationRouting
    {
        public static void RegisterApi(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/synchronization")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddApiExceptionFilter();

            routeGroup.MapGet("", async ([FromRoute] string boardId, [FromServices] ILoggerFactory loggerFactory, [FromServices] IpManager ipManager, [FromServices] BoardManager boardManager, [FromServices] ISynchronizationService synchronizationService, [FromServices] ApiService apiService, HttpContext httpContext) =>
            {
                var logger = loggerFactory.CreateLogger(typeof(SynchronizationRouting));

                var board = boardManager.GetBoard();

                if (!board.SynchronizationBoardAvailability && !board.SynchronizationThreadAvailability)
                {
                    httpContext.Response.StatusCode = 404;
                    return;
                }

                httpContext.Response.ContentType = ContentType.TextEventStream;

                var cancellationToken = httpContext.RequestAborted;

                using (var subscription = synchronizationService.Subscribe<PresentationSynchronizationMessage>(ipManager.GetIpVersion(), ipManager.GetIpNumber(), board.BoardId))
                {
                    try
                    {
                        await httpContext.Response.WriteAsync($"event:open{Environment.NewLine}{Environment.NewLine}", cancellationToken);
                        await httpContext.Response.Body.FlushAsync(cancellationToken);

                        await foreach (var presentationSynchronizationMessage in subscription.ReadAllData(cancellationToken))
                        {
                            var synchronizationMessageEvent = apiService.SerializeSynchronizationMessage(presentationSynchronizationMessage.Event, presentationSynchronizationMessage.Data);

                            await httpContext.Response.WriteAsync(synchronizationMessageEvent, cancellationToken);
                            await httpContext.Response.Body.FlushAsync(cancellationToken);
                        }
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                    }
                    catch (Exception exception)
                    {
                        logger.LogError(exception, "Exception occurred during {Method} method.", nameof(SynchronizationRouting));
                    }
                }
            })
            .WithName("Board.Presentation.Api.Synchronization")
            .AddApiBoardFilter();
        }
    }
}
