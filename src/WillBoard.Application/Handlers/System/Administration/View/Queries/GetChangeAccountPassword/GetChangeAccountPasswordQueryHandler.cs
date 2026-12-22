using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetChangeAccountPassword
{
    public class GetChangeAccountPasswordQueryHandler : IRequestHandler<GetChangeAccountPasswordQueryHandlerRequest, Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>>
    {
        private readonly IAccountCache _accountCache;
        private readonly AccountManager _accountManager;

        public GetChangeAccountPasswordQueryHandler(IAccountCache accountCache, AccountManager accountManager)
        {
            _accountCache = accountCache;
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>> Handle(GetChangeAccountPasswordQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (request.AccountId != requestAccount.AccountId && requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getChangeAccountPasswordViewModel = new GetChangeAccountPasswordViewModel()
            {
                Account = account
            };

            var response = new GetChangeAccountPasswordQueryHandlerResponse()
            {
                PageViewModel = getChangeAccountPasswordViewModel
            };

            return Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
