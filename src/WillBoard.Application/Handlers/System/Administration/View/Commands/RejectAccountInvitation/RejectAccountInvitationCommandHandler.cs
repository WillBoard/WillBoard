using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.RejectAccountInvitation
{
    public class RejectAccountInvitationCommandHandler : IRequestHandler<RejectAccountInvitationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IInvitationRepository _invitationRepository;
        private readonly IAccountCache _accountCache;
        private readonly IInvitationCache _invitationCache;

        public RejectAccountInvitationCommandHandler(AccountManager accountManager, IInvitationRepository invitationRepository, IAccountCache accountCache, IInvitationCache invitationCache)
        {
            _accountManager = accountManager;
            _invitationRepository = invitationRepository;
            _accountCache = accountCache;
            _invitationCache = invitationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(RejectAccountInvitationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();
            if (request.AccountId != requestAccount.AccountId && requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var invitation = await _invitationCache.GetAccountAsync(account.AccountId, request.InvitationId);
            if (invitation is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _invitationRepository.DeleteAsync(invitation.InvitationId);

            await _invitationCache.PurgeAccountAsync(invitation.AccountId);
            await _invitationCache.PurgeAccountCollectionAsync(invitation.AccountId);
            await _invitationCache.RemoveAccountCountAsync(invitation.AccountId);

            await _invitationCache.PurgeBoardAsync(invitation.BoardId);
            await _invitationCache.PurgeBoardCollectionAsync(invitation.BoardId);
            await _invitationCache.RemoveBoardCountAsync(invitation.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
