using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetConfigurations
{
    public class GetConfigurationsQueryHandler : IRequestHandler<GetConfigurationsQueryHandlerRequest, Result<GetConfigurationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IConfigurationCache _configurationCache;

        public GetConfigurationsQueryHandler(AccountManager accountManager, IConfigurationCache configurationCache)
        {
            _accountManager = accountManager;
            _configurationCache = configurationCache;
        }

        public async ValueTask<Result<GetConfigurationsQueryHandlerResponse, InternalError>> Handle(GetConfigurationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetConfigurationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var configurationCollection = await _configurationCache.GetCollectionAsync();

            var getConfigurationsViewModel = new GetConfigurationsViewModel()
            {
                ConfigurationCollection = configurationCollection
            };

            var response = new GetConfigurationsQueryHandlerResponse()
            {
                PageViewModel = getConfigurationsViewModel
            };

            return Result<GetConfigurationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
