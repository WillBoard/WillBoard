using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetInvitations
{
    public class GetInvitationsQueryHandlerRequest : IRequest<Result<GetInvitationsQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int Page { get; set; }
    }
}
