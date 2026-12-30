using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportBoard
{
    public class CreateReportBoardCommandHandler : IRequestHandler<CreateReportBoardCommandHandlerRequest, Status<InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IReportRepository _reportRepository;
        private readonly IReportCache _reportCache;
        private readonly IPostCache _postCache;

        public CreateReportBoardCommandHandler(IpManager ipManager, BoardManager boardManager, IDateTimeProvider dateTimeProvider, IReportRepository reportRepository, IReportCache reportCache, IPostCache postCache)
        {
            _ipManager = ipManager;
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _reportRepository = reportRepository;
            _reportCache = reportCache;
            _postCache = postCache;
        }

        public async ValueTask<Status<InternalError>> Handle(CreateReportBoardCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            if (request.Reason is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
            }

            var board = _boardManager.GetBoard();

            var post = await _postCache.GetAdaptedAsync(board, request.PostId);

            if (post is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (board.ReportBoardAvailability == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportBoardAvailability));
            }

            if (request.Reason.Length < board.ReportBoardLengthMinimum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportBoardReasonLengthMinimum));
            }

            if (request.Reason.Length > board.ReportBoardLengthMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportBoardReasonLengthMaximum));
            }

            var reportCollection = await _reportCache.GetBoardIpCollectionAsync(board.BoardId, _ipManager.GetIpVersion(), _ipManager.GetIpNumber());

            if (reportCollection.Count() >= board.ReportBoardIpMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportBoardIpMaximum));
            }

            var lastReport = reportCollection.OrderByDescending(r => r.Creation).FirstOrDefault();
            if (lastReport is not null && lastReport.Creation.AddSeconds(board.ReportBoardTimeMinimum) > _dateTimeProvider.UtcNow)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportBoardTimeMinimum));
            }

            var report = new Report
            {
                ReportId = Guid.NewGuid(),
                BoardId = board.BoardId,
                Creation = _dateTimeProvider.UtcNow,
                ReferenceBoardId = board.BoardId,
                ReferencePostId = post.PostId,
                IpVersion = _ipManager.GetIpVersion(),
                IpNumber = _ipManager.GetIpNumber(),
                Reason = request.Reason
            };

            await _reportRepository.CreateAsync(report);

            await _reportCache.RemoveBoardIpCollectionAsync(board.BoardId, _ipManager.GetIpVersion(), _ipManager.GetIpNumber());
            await _reportCache.PurgeBoardCollectionAsync(board.BoardId);
            await _reportCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
