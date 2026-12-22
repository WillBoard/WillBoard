using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteConfiguration
{
    public class GetDeleteConfigurationQueryHandler : IRequestHandler<GetDeleteConfigurationQueryHandlerRequest, Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IConfigurationCache _configurationCache;

        public GetDeleteConfigurationQueryHandler(AccountManager accountManager, IConfigurationCache configurationCache)
        {
            _accountManager = accountManager;
            _configurationCache = configurationCache;
        }

        public async ValueTask<Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>> Handle(GetDeleteConfigurationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var configuration = await _configurationCache.GetAsync(request.Key);

            if (configuration is null)
            {
                return Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteConfigurationViewModel = new GetDeleteConfigurationViewModel()
            {
                Configuration = configuration
            };

            var response = new GetDeleteConfigurationQueryHandlerResponse()
            {
                PageViewModel = getDeleteConfigurationViewModel
            };

            return Result<GetDeleteConfigurationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
