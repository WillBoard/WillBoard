using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountAuthentications
{
    public class GetAccountAuthenticationsQueryHandler : IRequestHandler<GetAccountAuthenticationsQueryHandlerRequest, Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IAccountCache _accountCache;
        private readonly IAuthenticationCache _authenticationCache;

        public GetAccountAuthenticationsQueryHandler(AccountManager accountManager, IAccountCache accountCache, IAuthenticationCache authenticationCache)
        {
            _accountManager = accountManager;
            _accountCache = accountCache;
            _authenticationCache = authenticationCache;
        }

        public async ValueTask<Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>> Handle(GetAccountAuthenticationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (request.AccountId != requestAccount.AccountId && requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var authenticationCount = await _authenticationCache.GetCountAsync(account.AccountId);
            var pageTotal = 1;

            if (authenticationCount > 0)
            {
                pageTotal = ((authenticationCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var authenticationCollection = await _authenticationCache.GetCollectionAsync(account.AccountId, (request.Page - 1) * 100, 100);

            var getAccountAuthenticationsViewModel = new GetAccountAuthenticationsViewModel()
            {
                Account = account,
                AuthenticationCollection = authenticationCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetAccountAuthenticationsQueryHandlerResponse()
            {
                PageViewModel = getAccountAuthenticationsViewModel
            };

            return Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
