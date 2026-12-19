using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdatePost
{
    public class GetUpdatePostQueryHandlerRequest : IRequest<Result<GetUpdatePostQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
    }
}
