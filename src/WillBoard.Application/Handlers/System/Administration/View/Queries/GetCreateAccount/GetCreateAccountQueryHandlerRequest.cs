using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateAccount
{
    public class GetCreateAccountQueryHandlerRequest : IRequest<Result<GetCreateAccountQueryHandlerResponse, InternalError>>
    {
    }
}
