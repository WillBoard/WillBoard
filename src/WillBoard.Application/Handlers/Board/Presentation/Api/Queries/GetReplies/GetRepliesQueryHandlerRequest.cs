using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetReplies
{
    public class GetRepliesQueryHandlerRequest : IRequest<Result<GetRepliesQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int ThreadId { get; set; }
        public int? Last { get; set; }
    }
}
