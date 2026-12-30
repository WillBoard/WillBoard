using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBoard
{
    public class GetCreateBoardQueryHandler : IRequestHandler<GetCreateBoardQueryHandlerRequest, Result<GetCreateBoardQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateBoardQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateBoardQueryHandlerResponse, InternalError>> Handle(GetCreateBoardQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateBoardQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateBoardViewModel = new GetCreateBoardViewModel();

            var response = new GetCreateBoardQueryHandlerResponse()
            {
                PageViewModel = getCreateBoardViewModel
            };

            return Result<GetCreateBoardQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
