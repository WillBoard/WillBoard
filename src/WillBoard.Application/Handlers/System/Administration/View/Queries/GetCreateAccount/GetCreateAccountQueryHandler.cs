using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateAccount
{
    public class GetCreateAccountQueryHandler : IRequestHandler<GetCreateAccountQueryHandlerRequest, Result<GetCreateAccountQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateAccountQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateAccountQueryHandlerResponse, InternalError>> Handle(GetCreateAccountQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateAccountQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateAccountViewModel = new GetCreateAccountViewModel();

            var response = new GetCreateAccountQueryHandlerResponse()
            {
                PageViewModel = getCreateAccountViewModel
            };

            return Result<GetCreateAccountQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
