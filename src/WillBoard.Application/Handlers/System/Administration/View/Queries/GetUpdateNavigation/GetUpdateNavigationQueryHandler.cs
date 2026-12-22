using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateNavigation
{
    public class GetUpdateNavigationQueryHandler : IRequestHandler<GetUpdateNavigationQueryHandlerRequest, Result<GetUpdateNavigationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly INavigationCache _navigationCache;

        public GetUpdateNavigationQueryHandler(AccountManager accountManager, INavigationCache navigationCache)
        {
            _accountManager = accountManager;
            _navigationCache = navigationCache;
        }

        public async ValueTask<Result<GetUpdateNavigationQueryHandlerResponse, InternalError>> Handle(GetUpdateNavigationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetUpdateNavigationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var navigation = await _navigationCache.GetAsync(request.NavigationId);

            if (navigation is null)
            {
                return Result<GetUpdateNavigationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateNavigationViewModel = new GetUpdateNavigationViewModel()
            {
                Navigation = navigation
            };

            var response = new GetUpdateNavigationQueryHandlerResponse()
            {
                PageViewModel = getUpdateNavigationViewModel
            };

            return Result<GetUpdateNavigationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
