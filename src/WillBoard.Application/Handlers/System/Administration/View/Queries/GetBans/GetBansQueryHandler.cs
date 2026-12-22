using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBans
{
    public class GetBansQueryHandler : IRequestHandler<GetBansQueryHandlerRequest, Result<GetBansQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanCache _banCache;

        public GetBansQueryHandler(AccountManager accountManager, IBanCache banCache)
        {
            _accountManager = accountManager;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetBansQueryHandlerResponse, InternalError>> Handle(GetBansQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetBansQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var banCount = await _banCache.GetSystemCountAsync();
            var pageTotal = 1;

            if (banCount > 0)
            {
                pageTotal = ((banCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetBansQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var banCollection = await _banCache.GetSystemCollectionAsync((request.Page - 1) * 100, 100);

            var getBansViewModel = new GetBansViewModel()
            {
                BanCollection = banCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetBansQueryHandlerResponse()
            {
                PageViewModel = getBansViewModel
            };

            return Result<GetBansQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
