using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccounts
{
    public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQueryHandlerRequest, Result<GetAccountsQueryHandlerResponse, InternalError>>
    {
        private readonly IAccountCache _accountCache;
        private readonly AccountManager _accountManager;

        public GetAccountsQueryHandler(IAccountCache accountCache, AccountManager accountManager)
        {
            _accountCache = accountCache;
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetAccountsQueryHandlerResponse, InternalError>> Handle(GetAccountsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetAccountsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var accountCount = await _accountCache.GetCountAsync();
            var pageMax = 1;

            if (accountCount > 0)
            {
                pageMax = ((accountCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageMax)
            {
                return Result<GetAccountsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }
            var accountCollection = await _accountCache.GetCollectionAsync((request.Page - 1) * 100, 100);

            var getAccountsViewModel = new GetAccountsViewModel()
            {
                AccountCollection = accountCollection,
                Page = request.Page,
                PageMax = pageMax
            };

            var response = new GetAccountsQueryHandlerResponse()
            {
                PageViewModel = getAccountsViewModel
            };

            return Result<GetAccountsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
