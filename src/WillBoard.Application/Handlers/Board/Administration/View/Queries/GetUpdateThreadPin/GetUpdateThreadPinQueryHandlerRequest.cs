using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadPin
{
    public class GetUpdateThreadPinQueryHandlerRequest : IRequest<Result<GetUpdateThreadPinQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
        public bool Pin { get; set; }
    }
}
