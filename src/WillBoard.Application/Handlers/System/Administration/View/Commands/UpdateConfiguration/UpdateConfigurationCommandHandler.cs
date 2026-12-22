using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateConfiguration
{
    public class UpdateConfigurationCommandHandler : IRequestHandler<UpdateConfigurationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IConfigurationRepository _configurationRepository;
        private readonly IConfigurationCache _configurationCache;

        public UpdateConfigurationCommandHandler(AccountManager accountManager, IConfigurationRepository configurationRepository, IConfigurationCache configurationCache)
        {
            _accountManager = accountManager;
            _configurationRepository = configurationRepository;
            _configurationCache = configurationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateConfigurationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var configuration = await _configurationCache.GetAsync(request.Key);

            if (configuration is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var configurationUpdate = new Configuration()
            {
                Key = configuration.Key,
                Type = request.Type
            };

            if (request.Type == ConfigurationType.Boolean)
            {
                if (bool.TryParse(request.Value, out bool booleanValue) == true)
                {
                    configurationUpdate.Value = booleanValue;
                }
                else
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
                }
            }

            if (request.Type == ConfigurationType.String)
            {
                configurationUpdate.Value = request.Value;
            }

            if (request.Type == ConfigurationType.Integer)
            {
                if (int.TryParse(request.Value, out int integerValue) == true)
                {
                    configurationUpdate.Value = integerValue;
                }
                else
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
                }
            }

            await _configurationRepository.UpdateAsync(configurationUpdate);

            await _configurationCache.RemoveCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
