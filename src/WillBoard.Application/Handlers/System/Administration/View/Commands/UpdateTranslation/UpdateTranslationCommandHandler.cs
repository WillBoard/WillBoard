using System.Linq;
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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateTranslation
{
    public class UpdateTranslationCommandHandler : IRequestHandler<UpdateTranslationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly ITranslationRepository _translationRepository;
        private readonly ITranslationCache _translationCache;

        public UpdateTranslationCommandHandler(AccountManager accountManager, ITranslationRepository translationRepository, ITranslationCache translationCache)
        {
            _accountManager = accountManager;
            _translationRepository = translationRepository;
            _translationCache = translationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateTranslationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var translationCollection = await _translationCache.GetCollectionAsync();
            var translation = translationCollection.FirstOrDefault(t => t.Language == request.Language && t.Key == request.Key);

            if (translation is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (request.Value is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            var translationUpdate = new Translation()
            {
                Language = translation.Language,
                Key = translation.Key,
                Value = request.Value,
            };

            await _translationRepository.UpdateAsync(translationUpdate);

            await _translationCache.RemoveDictionaryAsync(translation.Language);
            await _translationCache.RemoveCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
