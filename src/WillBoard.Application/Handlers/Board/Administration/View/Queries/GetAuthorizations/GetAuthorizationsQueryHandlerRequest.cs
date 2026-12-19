using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetAuthorizations
{
    public class GetAuthorizationsQueryHandlerRequest : IRequest<Result<GetAuthorizationsQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int Page { get; set; }
    }
}
