using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccounts
{
    public class GetAccountsQueryHandlerRequest : IRequest<Result<GetAccountsQueryHandlerResponse, InternalError>>
    {
        public int Page { get; set; }
    }
}
