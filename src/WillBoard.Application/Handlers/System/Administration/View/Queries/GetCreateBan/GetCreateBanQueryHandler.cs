using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBan
{
    public class GetCreateBanQueryHandler : IRequestHandler<GetCreateBanQueryHandlerRequest, Result<GetCreateBanQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateBanQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateBanQueryHandlerResponse, InternalError>> Handle(GetCreateBanQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateBanQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            UInt128.TryParse(request.IpNumber, out UInt128 ipNumber);

            var getCreateBanViewModel = new GetCreateBanViewModel()
            {
                IpVersion = request.IpVersion,
                IpNumber = ipNumber
            };

            var response = new GetCreateBanQueryHandlerResponse()
            {
                PageViewModel = getCreateBanViewModel
            };

            return Result<GetCreateBanQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
