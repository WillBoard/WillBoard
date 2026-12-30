using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteTranslation
{
    public class GetDeleteTranslationQueryHandler : IRequestHandler<GetDeleteTranslationQueryHandlerRequest, Result<GetDeleteTranslationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly ITranslationCache _translationCache;

        public GetDeleteTranslationQueryHandler(AccountManager accountManager, ITranslationCache translationCache)
        {
            _accountManager = accountManager;
            _translationCache = translationCache;
        }

        public async ValueTask<Result<GetDeleteTranslationQueryHandlerResponse, InternalError>> Handle(GetDeleteTranslationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetDeleteTranslationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var translationCollection = await _translationCache.GetCollectionAsync();
            var translation = translationCollection.FirstOrDefault(t => t.Language == request.Language && t.Key == request.Key);

            if (translation is null)
            {
                return Result<GetDeleteTranslationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteTranslationViewModel = new GetDeleteTranslationViewModel()
            {
                Translation = translation
            };

            var response = new GetDeleteTranslationQueryHandlerResponse()
            {
                PageViewModel = getDeleteTranslationViewModel
            };

            return Result<GetDeleteTranslationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
