using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteIpPosts
{
    public class GetDeleteIpPostsQueryHandler : IRequestHandler<GetDeleteIpPostsQueryHandlerRequest, Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetDeleteIpPostsQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>> Handle(GetDeleteIpPostsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            if (UInt128.TryParse(request.IpNumber, out UInt128 ipNumber) == false)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionIpDeletePosts) == false)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getDeleteIpPostsViewModel = new GetDeleteIpPostsViewModel()
            {
                BoardId = board.BoardId,
                IpVersion = request.IpVersion,
                IpNumber = ipNumber
            };

            var response = new GetDeleteIpPostsQueryHandlerResponse()
            {
                PageViewModel = getDeleteIpPostsViewModel
            };

            return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
