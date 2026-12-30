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

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateReportSystem
{
    public class CreateReportSystemCommandHandler : IRequestHandler<CreateReportSystemCommandHandlerRequest, Status<InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IConfigurationCache _configurationCache;
        private readonly IReportRepository _reportRepository;
        private readonly IReportCache _reportCache;
        private readonly IPostCache _postCache;

        public CreateReportSystemCommandHandler(IpManager ipManager, BoardManager boardManager, IDateTimeProvider dateTimeProvider, IConfigurationCache configurationCache, IReportRepository reportRepository, IReportCache reportCache, IPostCache postCache)
        {
            _ipManager = ipManager;
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _reportRepository = reportRepository;
            _configurationCache = configurationCache;
            _reportCache = reportCache;
            _postCache = postCache;
        }

        public async ValueTask<Status<InternalError>> Handle(CreateReportSystemCommandHandlerRequest request, CancellationToken cancellationToken)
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

            var reportSystem = await _configurationCache.GetAsync(ConfigurationKey.ReportSystemAvailability);
            if (reportSystem.Value == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportSystemAvailability));
            }

            var reportSystemLengthMinimum = await _configurationCache.GetAsync(ConfigurationKey.ReportSystemLengthMinimum);
            if (request.Reason.Length < reportSystemLengthMinimum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportSystemReasonLengthMinimum));
            }

            var reportSystemLengthMaximum = await _configurationCache.GetAsync(ConfigurationKey.ReportSystemLengthMaximum);
            if (request.Reason.Length > reportSystemLengthMaximum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportSystemReasonLengthMaximum));
            }

            var reportCollection = await _reportCache.GetSystemIpCollectionAsync(_ipManager.GetIpVersion(), _ipManager.GetIpNumber());

            var reportSystemIpMaximum = await _configurationCache.GetAsync(ConfigurationKey.ReportSystemIpMaximum);
            if (reportCollection.Count() >= reportSystemIpMaximum.Value)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportSystemIpMaximum));
            }

            var lastReport = reportCollection.OrderByDescending(r => r.Creation).FirstOrDefault();
            var reportSystemTimeMinimum = await _configurationCache.GetAsync(ConfigurationKey.ReportSystemTimeMinimum);
            if (lastReport is not null && lastReport.Creation.AddSeconds(reportSystemTimeMinimum.Value) > _dateTimeProvider.UtcNow)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReportSystemTimeMinimum));
            }

            var report = new Report
            {
                ReportId = Guid.NewGuid(),
                BoardId = null,
                Creation = _dateTimeProvider.UtcNow,
                ReferenceBoardId = board.BoardId,
                ReferencePostId = post.PostId,
                IpVersion = _ipManager.GetIpVersion(),
                IpNumber = _ipManager.GetIpNumber(),
                Reason = request.Reason
            };

            await _reportRepository.CreateAsync(report);

            await _reportCache.RemoveSystemIpCollectionAsync(_ipManager.GetIpVersion(), _ipManager.GetIpNumber());
            await _reportCache.PurgeSystemCollectionAsync();
            await _reportCache.RemoveSystemCountAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
