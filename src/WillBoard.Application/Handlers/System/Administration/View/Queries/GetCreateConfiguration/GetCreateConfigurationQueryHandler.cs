using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateConfiguration
{
    public class GetCreateConfigurationQueryHandler : IRequestHandler<GetCreateConfigurationQueryHandlerRequest, Result<GetCreateConfigurationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateConfigurationQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateConfigurationQueryHandlerResponse, InternalError>> Handle(GetCreateConfigurationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateConfigurationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateConfigurationViewModel = new GetCreateConfigurationViewModel();

            var response = new GetCreateConfigurationQueryHandlerResponse()
            {
                PageViewModel = getCreateConfigurationViewModel
            };

            return Result<GetCreateConfigurationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
