using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCache
{
    public class GetCacheQueryHandler : IRequestHandler<GetCacheQueryHandlerRequest, Result<GetCacheQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetCacheQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetCacheQueryHandlerResponse, InternalError>> Handle(GetCacheQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCacheQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var boardCollection = await _boardCache.GetCollectionAsync();

            var getCacheViewModel = new GetCacheViewModel()
            {
                BoardCollection = boardCollection
            };

            var response = new GetCacheQueryHandlerResponse()
            {
                PageViewModel = getCacheViewModel
            };

            return Result<GetCacheQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
