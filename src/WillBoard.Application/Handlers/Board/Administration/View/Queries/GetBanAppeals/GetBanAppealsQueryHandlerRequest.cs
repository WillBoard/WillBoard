using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsQueryHandlerRequest : IRequest<Result<GetBanAppealsQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int Page { get; set; }
    }
}
