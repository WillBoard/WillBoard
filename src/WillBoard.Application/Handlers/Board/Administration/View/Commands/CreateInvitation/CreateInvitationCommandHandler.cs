using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.CreateInvitation
{
    public class CreateInvitationCommandHandler : IRequestHandler<CreateInvitationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IInvitationRepository _invitationRepository;
        private readonly IBoardCache _boardCache;
        private readonly IAccountCache _accountCache;
        private readonly IConfigurationCache _configurationCache;
        private readonly IInvitationCache _invitationCache;

        public CreateInvitationCommandHandler(
            AccountManager accountManager,
            IDateTimeProvider dateTimeProvider,
            IInvitationRepository invitationRepository,
            IBoardCache boardCache,
            IAccountCache accountCache,
            IConfigurationCache configurationCache,
            IInvitationCache invitationCache)
        {
            _accountManager = accountManager;
            _dateTimeProvider = dateTimeProvider;
            _invitationRepository = invitationRepository;
            _boardCache = boardCache;
            _accountCache = accountCache;
            _configurationCache = configurationCache;
            _invitationCache = invitationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(CreateInvitationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionInvitationCreate) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var user = await _accountCache.GetAsync(request.AccountId);

            if (user is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (user.Active == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (string.IsNullOrEmpty(request.Message) == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvitationFieldMessageRequirement));
            }

            var invitationLengthMinimum = await _configurationCache.GetAsync(ConfigurationKey.InvitationLengthMinimum);
            if (request.Message.Length < invitationLengthMinimum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvitationFieldMessageLengthMinimum));
            }

            var invitationLengthMaximum = await _configurationCache.GetAsync(ConfigurationKey.InvitationLengthMaximum);
            if (request.Message.Length > invitationLengthMaximum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvitationFieldMessageLengthMaximum));
            }

            var count = await _invitationCache.GetBoardCountAsync(board.BoardId);
            var invitationBoardMaximum = await _configurationCache.GetAsync(ConfigurationKey.InvitationBoardMaximum);
            if (count >= invitationBoardMaximum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvitationBoardMaximum));
            }

            var invitation = new Invitation()
            {
                InvitationId = Guid.NewGuid(),
                AccountId = user.AccountId,
                BoardId = board.BoardId,
                Creation = _dateTimeProvider.UtcNow,
                Message = request.Message
            };

            await _invitationRepository.CreateAsync(invitation);

            await _invitationCache.PurgeAccountAsync(invitation.AccountId);
            await _invitationCache.PurgeAccountCollectionAsync(invitation.AccountId);
            await _invitationCache.RemoveAccountCountAsync(invitation.AccountId);

            await _invitationCache.PurgeBoardAsync(board.BoardId);
            await _invitationCache.PurgeBoardCollectionAsync(board.BoardId);
            await _invitationCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
