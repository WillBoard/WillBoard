using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteNavigation
{
    public class GetDeleteNavigationQueryHandler : IRequestHandler<GetDeleteNavigationQueryHandlerRequest, Result<GetDeleteNavigationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly INavigationCache _navigationCache;

        public GetDeleteNavigationQueryHandler(AccountManager accountManager, INavigationCache navigationCache)
        {
            _accountManager = accountManager;
            _navigationCache = navigationCache;
        }

        public async ValueTask<Result<GetDeleteNavigationQueryHandlerResponse, InternalError>> Handle(GetDeleteNavigationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetDeleteNavigationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var navigation = await _navigationCache.GetAsync(request.NavigationId);

            if (navigation is null)
            {
                return Result<GetDeleteNavigationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteNavigationViewModel = new GetDeleteNavigationViewModel()
            {
                Navigation = navigation
            };

            var response = new GetDeleteNavigationQueryHandlerResponse()
            {
                PageViewModel = getDeleteNavigationViewModel
            };

            return Result<GetDeleteNavigationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
