using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccount
{
    public class GetAccountQueryHandler : IRequestHandler<GetAccountQueryHandlerRequest, Result<GetAccountQueryHandlerResponse, InternalError>>
    {
        private readonly IAccountCache _accountCache;
        private readonly AccountManager _accountManager;

        public GetAccountQueryHandler(IAccountCache accountCache, AccountManager accountManager)
        {
            _accountCache = accountCache;
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetAccountQueryHandlerResponse, InternalError>> Handle(GetAccountQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (request.AccountId != requestAccount.AccountId && requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetAccountQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<GetAccountQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getAccountViewModel = new GetAccountViewModel()
            {
                Account = account
            };

            var response = new GetAccountQueryHandlerResponse()
            {
                PageViewModel = getAccountViewModel
            };

            return Result<GetAccountQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
