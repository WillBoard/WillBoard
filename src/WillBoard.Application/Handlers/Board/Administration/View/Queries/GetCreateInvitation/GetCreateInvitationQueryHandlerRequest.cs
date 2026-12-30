using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateInvitation
{
    public class GetCreateInvitationQueryHandlerRequest : IRequest<Result<GetCreateInvitationQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
    }
}
