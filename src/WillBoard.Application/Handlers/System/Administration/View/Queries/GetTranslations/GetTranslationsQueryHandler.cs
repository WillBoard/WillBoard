using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetTranslations
{
    public class GetTranslationsQueryHandler : IRequestHandler<GetTranslationsQueryHandlerRequest, Result<GetTranslationsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly ITranslationCache _translationCache;

        public GetTranslationsQueryHandler(AccountManager accountManager, ITranslationCache translationCache)
        {
            _accountManager = accountManager;
            _translationCache = translationCache;
        }

        public async ValueTask<Result<GetTranslationsQueryHandlerResponse, InternalError>> Handle(GetTranslationsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetTranslationsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var translationCollection = await _translationCache.GetCollectionAsync();

            var getTranslationsViewModel = new GetTranslationsViewModel()
            {
                TranslationCollection = translationCollection
            };

            var response = new GetTranslationsQueryHandlerResponse()
            {
                PageViewModel = getTranslationsViewModel
            };

            return Result<GetTranslationsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
