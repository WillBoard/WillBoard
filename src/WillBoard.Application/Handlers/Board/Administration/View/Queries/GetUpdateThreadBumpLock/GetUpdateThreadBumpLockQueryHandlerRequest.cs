using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadBumpLock
{
    public class GetUpdateThreadBumpLockQueryHandlerRequest : IRequest<Result<GetUpdateThreadBumpLockQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
        public bool BumpLock { get; set; }
    }
}
