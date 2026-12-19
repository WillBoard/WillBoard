using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsQueryHandler : IRequestHandler<GetBanAppealsQueryHandlerRequest, Result<GetBanAppealsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanAppealCache _banAppealCache;

        public GetBanAppealsQueryHandler(AccountManager accountManager, IBanAppealCache banAppealCache)
        {
            _accountManager = accountManager;
            _banAppealCache = banAppealCache;
        }

        public async ValueTask<Result<GetBanAppealsQueryHandlerResponse, InternalError>> Handle(GetBanAppealsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var banAppealCount = await _banAppealCache.GetSystemCountAsync();
            var pageMax = 1;

            if (banAppealCount > 0)
            {
                pageMax = ((banAppealCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageMax)
            {
                return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var banAppealCollection = await _banAppealCache.GetSystemCollectionAsync((request.Page - 1) * 100, 100);

            var getBanAppealsViewModel = new GetBanAppealsViewModel()
            {
                BanAppealCollection = banAppealCollection,
                Page = request.Page,
                PageMax = pageMax
            };

            var response = new GetBanAppealsQueryHandlerResponse()
            {
                PageViewModel = getBanAppealsViewModel
            };

            return Result<GetBanAppealsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
