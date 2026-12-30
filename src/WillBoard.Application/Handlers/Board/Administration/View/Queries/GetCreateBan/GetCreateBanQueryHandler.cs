using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateBan
{
    public class GetCreateBanQueryHandler : IRequestHandler<GetCreateBanQueryHandlerRequest, Result<GetCreateBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetCreateBanQueryHandler(IBoardCache boardCache, AccountManager accountManager)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetCreateBanQueryHandlerResponse, InternalError>> Handle(GetCreateBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetCreateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanCreate) == false)
            {
                return Result<GetCreateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            UInt128.TryParse(request.IpNumber, out UInt128 ipNumber);

            var getCreateBanViewModel = new GetCreateBanViewModel()
            {
                BoardId = request.BoardId,
                IpVersion = request.IpVersion,
                IpNumber = ipNumber
            };

            var response = new GetCreateBanQueryHandlerResponse()
            {
                PageViewModel = getCreateBanViewModel
            };

            return Result<GetCreateBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
