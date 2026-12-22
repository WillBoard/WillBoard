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

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateTranslation
{
    public class GetUpdateTranslationQueryHandler : IRequestHandler<GetUpdateTranslationQueryHandlerRequest, Result<GetUpdateTranslationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly ITranslationCache _translationCache;

        public GetUpdateTranslationQueryHandler(AccountManager accountManager, ITranslationCache translationCache)
        {
            _accountManager = accountManager;
            _translationCache = translationCache;
        }

        public async ValueTask<Result<GetUpdateTranslationQueryHandlerResponse, InternalError>> Handle(GetUpdateTranslationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetUpdateTranslationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var translationCollection = await _translationCache.GetCollectionAsync();
            var translation = translationCollection.FirstOrDefault(t => t.Language == request.Language && t.Key == request.Key);

            if (translation is null)
            {
                return Result<GetUpdateTranslationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateTranslationViewModel = new GetUpdateTranslationViewModel()
            {
                Translation = translation
            };

            var response = new GetUpdateTranslationQueryHandlerResponse()
            {
                PageViewModel = getUpdateTranslationViewModel
            };

            return Result<GetUpdateTranslationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
