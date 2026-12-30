using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCopyThread
{
    public class GetCopyThreadQueryHandlerRequest : IRequest<Result<GetCopyThreadQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
    }
}
