using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsQueryHandlerRequest : IRequest<Result<GetBanAppealsQueryHandlerResponse, InternalError>>
    {
        public int Page { get; set; }
    }
}
