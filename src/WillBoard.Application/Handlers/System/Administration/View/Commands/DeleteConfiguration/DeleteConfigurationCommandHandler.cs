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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteConfiguration
{
    public class DeleteConfigurationCommandHandler : IRequestHandler<DeleteConfigurationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IConfigurationRepository _configurationRepository;
        private readonly IConfigurationCache _configurationCache;

        public DeleteConfigurationCommandHandler(AccountManager accountManager, IConfigurationRepository configurationRepository, IConfigurationCache configurationCache)
        {
            _accountManager = accountManager;
            _configurationRepository = configurationRepository;
            _configurationCache = configurationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteConfigurationCommandHandlerRequest request, CancellationToken cancellationToken)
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

            await _configurationRepository.DeleteAsync(configuration.Key);

            await _configurationCache.RemoveCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
