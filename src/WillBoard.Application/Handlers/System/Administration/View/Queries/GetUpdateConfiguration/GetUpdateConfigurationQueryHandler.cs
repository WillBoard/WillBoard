using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateConfiguration
{
    public class GetUpdateConfigurationQueryHandler : IRequestHandler<GetUpdateConfigurationQueryHandlerRequest, Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IConfigurationCache _configurationCache;

        public GetUpdateConfigurationQueryHandler(AccountManager accountManager, IConfigurationCache configurationCache)
        {
            _accountManager = accountManager;
            _configurationCache = configurationCache;
        }

        public async ValueTask<Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>> Handle(GetUpdateConfigurationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var configuration = await _configurationCache.GetAsync(request.Key);

            if (configuration is null)
            {
                return Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateConfigurationViewModel = new GetUpdateConfigurationViewModel()
            {
                Configuration = configuration
            };

            var response = new GetUpdateConfigurationQueryHandlerResponse()
            {
                PageViewModel = getUpdateConfigurationViewModel
            };

            return Result<GetUpdateConfigurationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
