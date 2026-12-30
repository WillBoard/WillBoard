using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteAuthorization
{
    public class GetDeleteAuthorizationQueryHandler : IRequestHandler<GetDeleteAuthorizationQueryHandlerRequest, Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IAuthorizationCache _authorizationCache;

        public GetDeleteAuthorizationQueryHandler(AccountManager accountManager, IBoardCache boardCache, IAuthorizationCache authorizationCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _authorizationCache = authorizationCache;
        }

        public async ValueTask<Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>> Handle(GetDeleteAuthorizationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionAuthorizationDelete) == false)
            {
                return Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var authorization = await _authorizationCache.GetBoardAsync(request.BoardId, request.AuthorizationId);

            if (authorization is null || authorization.BoardId != request.BoardId)
            {
                return Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getDeleteAuthorizationViewModel = new GetDeleteAuthorizationViewModel()
            {
                Authorization = authorization
            };

            var response = new GetDeleteAuthorizationQueryHandlerResponse()
            {
                PageViewModel = getDeleteAuthorizationViewModel
            };

            return Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
