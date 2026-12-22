using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateBan
{
    public class GetUpdateBanQueryHandler : IRequestHandler<GetUpdateBanQueryHandlerRequest, Result<GetUpdateBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanCache _banCache;

        public GetUpdateBanQueryHandler(AccountManager accountManager, IBanCache banCache)
        {
            _accountManager = accountManager;
            _banCache = banCache;
        }

        public async ValueTask<Result<GetUpdateBanQueryHandlerResponse, InternalError>> Handle(GetUpdateBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetSystemAsync(request.BanId);

            if (ban is null || ban.BoardId is not null)
            {
                return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getUpdateBanViewModel = new GetUpdateBanViewModel()
            {
                Ban = ban
            };

            var response = new GetUpdateBanQueryHandlerResponse()
            {
                PageViewModel = getUpdateBanViewModel
            };

            return Result<GetUpdateBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
