using System;
using System.Linq;
using System.Text.RegularExpressions;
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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateTranslation
{
    public class CreateTranslationCommandHandler : IRequestHandler<CreateTranslationCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly ITranslationRepository _translationRepository;
        private readonly ITranslationCache _translationCache;

        public CreateTranslationCommandHandler(AccountManager accountManager, ITranslationRepository translationRepository, ITranslationCache translationCache)
        {
            _accountManager = accountManager;
            _translationRepository = translationRepository;
            _translationCache = translationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(CreateTranslationCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (string.IsNullOrEmpty(request.Language) == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            if (string.IsNullOrEmpty(request.Key) == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            if (Regex.IsMatch(request.Language, "^[a-zA-Z0-9]{1,32}$") == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            if (Regex.IsMatch(request.Key, "^[a-zA-Z0-9]{1,128}$") == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            if (request.Value is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            var translationCollection = await _translationCache.GetCollectionAsync();
            var currentTranslation = translationCollection.FirstOrDefault(t => string.Equals(t.Language, request.Language, StringComparison.OrdinalIgnoreCase) == true && string.Equals(t.Key, request.Key, StringComparison.OrdinalIgnoreCase) == true);

            if (currentTranslation is not null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            var translation = new Translation()
            {
                Language = request.Language,
                Key = request.Key,
                Value = request.Value
            };

            await _translationRepository.CreateAsync(translation);

            await _translationCache.RemoveDictionaryAsync(translation.Language);
            await _translationCache.RemoveCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
