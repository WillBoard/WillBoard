using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateThreadReplyLock
{
    public class UpdateThreadReplyLockCommandHandler : IRequestHandler<UpdateThreadReplyLockCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IPostRepository _postRepository;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;

        public UpdateThreadReplyLockCommandHandler(AccountManager accountManager, IPostRepository postRepository, IBoardCache boardCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _postRepository = postRepository;
            _boardCache = boardCache;
            _postCache = postCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateThreadReplyLockCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadReplyLock) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null || post.ThreadId is not null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _postRepository.UpdateReplyLockAsync(post.BoardId, post.PostId, request.ReplyLock);

            await _postCache.PurgeAdaptedCollectionAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
