using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetVerification
{
    public class GetVerificationQueryHandlerRequest : IRequest<Result<GetVerificationQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public bool Thread { get; set; }
    }
}
