using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetReports
{
    public class GetReportsQueryHandler : IRequestHandler<GetReportsQueryHandlerRequest, Result<GetReportsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IReportCache _reportCache;
        private readonly IPostCache _postCache;

        public GetReportsQueryHandler(AccountManager accountManager, IBoardCache boardCache, IReportCache reportCache, IPostCache postCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _reportCache = reportCache;
            _postCache = postCache;
        }

        public async ValueTask<Result<GetReportsQueryHandlerResponse, InternalError>> Handle(GetReportsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetReportsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionReportRead) == false)
            {
                return Result<GetReportsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var reportCount = await _reportCache.GetBoardCountAsync(board.BoardId);
            var pageTotal = 1;

            if (reportCount > 0)
            {
                pageTotal = ((reportCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetReportsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var reportCollection = await _reportCache.GetBoardCollectionAsync(board.BoardId, (request.Page - 1) * 100, 100);

            var reportDictionary = new Dictionary<Report, Post>();
            foreach (var report in reportCollection)
            {
                var post = await _postCache.GetAdaptedAsync(board, report.ReferencePostId);
                reportDictionary.Add(report, post);
            }

            var getReportsViewModel = new GetReportsViewModel()
            {
                Board = board,
                ReportDictionary = reportDictionary,
                PageCurrent = request.Page,
                PageTotal = pageTotal
            };

            var response = new GetReportsQueryHandlerResponse()
            {
                PageViewModel = getReportsViewModel
            };

            return Result<GetReportsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
