using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBoards
{
    public class GetBoardsQueryHandler : IRequestHandler<GetBoardsQueryHandlerRequest, Result<GetBoardsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetBoardsQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetBoardsQueryHandlerResponse, InternalError>> Handle(GetBoardsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();
            var requestAuthorizationCollection = _accountManager.GetAuthorizationCollection();

            IEnumerable<Core.Entities.Board> boardCollection = await _boardCache.GetCollectionAsync();

            if (requestAccount.Type != AccountType.Administrator)
            {
                boardCollection = boardCollection.Where(b => requestAuthorizationCollection.Select(a => a.BoardId).Contains(b.BoardId) == true);
            }

            var pageBoardCollection = boardCollection.Skip((request.Page - 1) * 100).Take(100);

            int pageTotal = 1;

            if (boardCollection.Count() > 0)
            {
                pageTotal = ((boardCollection.Count() - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetBoardsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getBoardsViewModel = new GetBoardsViewModel()
            {
                BoardCollection = pageBoardCollection,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetBoardsQueryHandlerResponse()
            {
                PageViewModel = getBoardsViewModel
            };

            return Result<GetBoardsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
