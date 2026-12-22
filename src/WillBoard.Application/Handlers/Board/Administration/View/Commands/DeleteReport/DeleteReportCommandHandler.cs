using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.DeleteReport
{
    public class DeleteReportCommandHandler : IRequestHandler<DeleteReportCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IReportRepository _reportRepository;
        private readonly IBoardCache _boardCache;
        private readonly IReportCache _reportCache;

        public DeleteReportCommandHandler(AccountManager accountManager, IReportRepository reportRepository, IBoardCache boardCache, IReportCache reportCache)
        {
            _accountManager = accountManager;
            _reportRepository = reportRepository;
            _boardCache = boardCache;
            _reportCache = reportCache;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteReportCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionReportDelete) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var report = await _reportCache.GetBoardAsync(board.BoardId, request.ReportId);

            if (report is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _reportRepository.DeleteAsync(report.ReportId);

            await _reportCache.RemoveBoardAsync(board.BoardId, request.ReportId);
            await _reportCache.RemoveBoardIpCollectionAsync(board.BoardId, report.IpVersion, report.IpNumber);
            await _reportCache.PurgeBoardCollectionAsync(board.BoardId);
            await _reportCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
