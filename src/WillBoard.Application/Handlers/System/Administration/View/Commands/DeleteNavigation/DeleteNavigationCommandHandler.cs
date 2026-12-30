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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteNavigation
{
    public class DeleteNavigationCommandHandler : IRequestHandler<DeleteNavigationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly INavigationRepository _navigationRepository;
        private readonly INavigationCache _navigationCache;

        public DeleteNavigationCommandHandler(AccountManager accountManager, INavigationRepository navigationRepository, INavigationCache navigationCache)
        {
            _accountManager = accountManager;
            _navigationRepository = navigationRepository;
            _navigationCache = navigationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteNavigationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var navigation = await _navigationCache.GetAsync(request.NavigationId);

            if (navigation is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _navigationRepository.DeleteAsync(navigation.NavigationId);

            await _navigationCache.RemoveCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
