using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCreateReport
{
    public class GetCreateReportQueryHandler : IRequestHandler<GetCreateReportQueryHandlerRequest, Result<GetCreateReportQueryHandlerResponse, InternalError>>
    {
        private readonly BoardManager _boardManager;
        private readonly IPostCache _postCache;

        public GetCreateReportQueryHandler(BoardManager boardManager, IPostCache postCache)
        {
            _boardManager = boardManager;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetCreateReportQueryHandlerResponse, InternalError>> Handle(GetCreateReportQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = _boardManager.GetBoard();
            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null)
            {
                return Result<GetCreateReportQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var getCreateReportViewModel = new GetCreateReportViewModel()
            {
                Post = post
            };

            var response = new GetCreateReportQueryHandlerResponse()
            {
                PageViewModel = getCreateReportViewModel
            };

            return Result<GetCreateReportQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
