using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteBan
{
    public class GetDeleteBanQueryHandler : IRequestHandler<GetDeleteBanQueryHandlerRequest, Result<GetDeleteBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanCache _banCache;

        public GetDeleteBanQueryHandler(AccountManager accountManager, IBanCache banCache)
        {
            _accountManager = accountManager;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetDeleteBanQueryHandlerResponse, InternalError>> Handle(GetDeleteBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetSystemAsync(request.BanId);

            if (ban is null || ban.BoardId is not null)
            {
                return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteBanViewModel = new GetDeleteBanViewModel()
            {
                Ban = ban
            };

            var response = new GetDeleteBanQueryHandlerResponse()
            {
                PageViewModel = getDeleteBanViewModel
            };

            return Result<GetDeleteBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
