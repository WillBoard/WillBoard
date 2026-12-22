using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteReport
{
    public class DeleteReportCommandHandler : IRequestHandler<DeleteReportCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IReportRepository _reportRepository;
        private readonly IReportCache _reportCache;

        public DeleteReportCommandHandler(AccountManager accountManager, IReportRepository reportRepository, IReportCache reportCache)
        {
            _accountManager = accountManager;
            _reportRepository = reportRepository;
            _reportCache = reportCache;
        }

        public async ValueTask<Status<InternalError>> Handle(DeleteReportCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var report = await _reportCache.GetSystemAsync(request.ReportId);

            if (report is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            await _reportRepository.DeleteAsync(report.ReportId);

            await _reportCache.RemoveSystemAsync(request.ReportId);
            await _reportCache.RemoveSystemIpCollectionAsync(report.IpVersion, report.IpNumber);
            await _reportCache.PurgeSystemCollectionAsync();
            await _reportCache.RemoveSystemCountAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
