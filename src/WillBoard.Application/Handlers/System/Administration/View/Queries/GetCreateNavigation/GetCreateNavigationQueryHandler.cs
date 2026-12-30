using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateNavigation
{
    public class GetCreateNavigationQueryHandler : IRequestHandler<GetCreateNavigationQueryHandlerRequest, Result<GetCreateNavigationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateNavigationQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateNavigationQueryHandlerResponse, InternalError>> Handle(GetCreateNavigationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateNavigationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateNavigationViewModel = new GetCreateNavigationViewModel();

            var response = new GetCreateNavigationQueryHandlerResponse()
            {
                PageViewModel = getCreateNavigationViewModel
            };

            return Result<GetCreateNavigationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
