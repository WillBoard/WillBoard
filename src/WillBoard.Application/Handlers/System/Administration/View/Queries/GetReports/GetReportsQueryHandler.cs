using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetReports
{
    public class GetReportsQueryHandler : IRequestHandler<GetReportsQueryHandlerRequest, Result<GetReportsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IReportCache _reportCache;

        public GetReportsQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache, IReportCache reportCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
            _reportCache = reportCache;
        }

        public async ValueTask<Result<GetReportsQueryHandlerResponse, InternalError>> Handle(GetReportsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetReportsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var reportCount = await _reportCache.GetSystemCountAsync();
            var pageTotal = 1;

            if (reportCount > 0)
            {
                pageTotal = ((reportCount - 1) / 100) + 1;
            }

            if (request.Page < 1 || request.Page > pageTotal)
            {
                return Result<GetReportsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            var reportCollection = await _reportCache.GetSystemCollectionAsync((request.Page - 1) * 100, 100);

            var reportDictionary = new Dictionary<Report, Post>();
            foreach (var report in reportCollection)
            {
                var board = await _boardCache.GetAsync(report.ReferenceBoardId);
                Post post = null;

                if (board is not null)
                {
                    post = await _postCache.GetAdaptedAsync(board, report.ReferencePostId);
                }

                reportDictionary.Add(report, post);
            }

            var getReportsViewModel = new GetReportsViewModel()
            {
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
