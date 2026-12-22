using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetNavigations
{
    public class GetNavigationsQueryHandler : IRequestHandler<GetNavigationsQueryHandlerRequest, Result<GetNavigationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly INavigationCache _navigationCache;

        public GetNavigationsQueryHandler(AccountManager accountManager, INavigationCache navigationCache)
        {
            _accountManager = accountManager;
            _navigationCache = navigationCache;
        }

        public async ValueTask<Result<GetNavigationsQueryHandlerResponse, InternalError>> Handle(GetNavigationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetNavigationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var navigationCollection = await _navigationCache.GetCollectionAsync();

            var getNavigationsViewModel = new GetNavigationsViewModel()
            {
                NavigationCollection = navigationCollection
            };

            var response = new GetNavigationsQueryHandlerResponse()
            {
                PageViewModel = getNavigationsViewModel
            };

            return Result<GetNavigationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
