using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetPost
{
    public class GetPostQueryHandlerRequest : IRequest<Result<GetPostQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
    }
}
