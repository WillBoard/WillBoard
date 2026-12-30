using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountInvitations
{
    public class GetAccountInvitationsQueryHandler : IRequestHandler<GetAccountInvitationsQueryHandlerRequest, Result<GetAccountInvitationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IAccountCache _accountCache;
        private readonly IInvitationCache _invitationCache;

        public GetAccountInvitationsQueryHandler(AccountManager accountManager, IAccountCache accountCache, IInvitationCache invitationCache)
        {
            _accountManager = accountManager;
            _accountCache = accountCache;
            _invitationCache = invitationCache;
        }

        public async ValueTask<Result<GetAccountInvitationsQueryHandlerResponse, InternalError>> Handle(GetAccountInvitationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();
            if (request.AccountId != requestAccount.AccountId && requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetAccountInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<GetAccountInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var invitationCount = await _invitationCache.GetAccountCountAsync(account.AccountId);
            var pageTotal = 1;

            if (invitationCount > 0)
            {
                pageTotal = ((invitationCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetAccountInvitationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var invitationCollection = await _invitationCache.GetAccountCollectionAsync(account.AccountId, (request.Page - 1) * 100, 100);

            var getAccountInvitationsViewModel = new GetAccountInvitationsViewModel()
            {
                Account = account,
                InvitationCollection = invitationCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetAccountInvitationsQueryHandlerResponse()
            {
                PageViewModel = getAccountInvitationsViewModel
            };

            return Result<GetAccountInvitationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
