using System.Text;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Inspection.Api.Queries.GetPost;
using WillBoard.Application.Handlers.Board.Inspection.Api.Queries.GetReplies;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Inspection
{
    public static class PostRouting
    {
        public static void RegisterApi(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.BoardInspection)
                .AddApiExceptionFilter()
                .AddApiAuthenticationFilter();

            routeGroup.MapGet("/posts/{postId:postId}", async ([FromRoute] string boardId, [FromRoute] int postId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ApiService apiService) =>
            {
                var query = new GetPostQueryHandlerRequest()
                {
                    BoardId = boardId,
                    PostId = postId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Inspection.Api.GetPost")
            .AddApiBoardFilter();

            routeGroup.MapGet("/replies/{threadId:threadId}/{last:last?}", async ([FromRoute] string boardId, [FromRoute] int threadId, [FromRoute] int? last, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ApiService apiService) =>
            {
                var query = new GetRepliesQueryHandlerRequest()
                {
                    BoardId = boardId,
                    ThreadId = threadId,
                    Last = last
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.BoardInspectionApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Inspection.Api.GetReplies")
            .AddApiBoardFilter();
        }
    }
}
