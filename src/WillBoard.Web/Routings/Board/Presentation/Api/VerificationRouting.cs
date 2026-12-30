using System.Text;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetVerification;
using WillBoard.Core.Constants;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation.Api
{
    public static class VerificationRouting
    {
        public static void Register(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder.MapGroup("/verification");

            routeGroup.MapGet("/{thread:thread}", async ([FromRoute] string boardId, [FromRoute] bool thread, [FromServices] IMediator mediator, [FromServices] ApiService apiService, [FromServices] ErrorService errorService) =>
            {
                var query = new GetVerificationQueryHandlerRequest()
                {
                    BoardId = boardId,
                    Thread = thread
                };

                var result = await mediator.Send(query);

                if (result.Success == false)
                {
                    return await errorService.BoardPresentationApiErrorAsync(result.Error);
                }

                var json = apiService.SerializeData(result.Value.DataApiModel);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.GetVerification")
            .AddApiBoardFilter();
        }
    }
}
