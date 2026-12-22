using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateAccount
{
    public class GetUpdateAccountQueryHandler : IRequestHandler<GetUpdateAccountQueryHandlerRequest, Result<GetUpdateAccountQueryHandlerResponse, InternalError>>
    {
        private readonly IAccountCache _accountCache;
        private readonly AccountManager _accountManager;

        public GetUpdateAccountQueryHandler(IAccountCache accountCache, AccountManager accountManager)
        {
            _accountCache = accountCache;
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetUpdateAccountQueryHandlerResponse, InternalError>> Handle(GetUpdateAccountQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetUpdateAccountQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<GetUpdateAccountQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateAccountViewModel = new GetUpdateAccountViewModel()
            {
                Account = account
            };

            var response = new GetUpdateAccountQueryHandlerResponse()
            {
                PageViewModel = getUpdateAccountViewModel
            };

            return Result<GetUpdateAccountQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
