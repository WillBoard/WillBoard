using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadReplyLock
{
    public class GetUpdateThreadReplyLockQueryHandlerRequest : IRequest<Result<GetUpdateThreadReplyLockQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
        public bool ReplyLock { get; set; }
    }
}
