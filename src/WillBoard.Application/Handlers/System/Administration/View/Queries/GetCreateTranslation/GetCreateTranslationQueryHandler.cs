using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateTranslation
{
    public class GetCreateTranslationQueryHandler : IRequestHandler<GetCreateTranslationQueryHandlerRequest, Result<GetCreateTranslationQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;

        public GetCreateTranslationQueryHandler(AccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async ValueTask<Result<GetCreateTranslationQueryHandlerResponse, InternalError>> Handle(GetCreateTranslationQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetCreateTranslationQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var getCreateTranslationViewModel = new GetCreateTranslationViewModel();

            var response = new GetCreateTranslationQueryHandlerResponse()
            {
                PageViewModel = getCreateTranslationViewModel
            };

            return Result<GetCreateTranslationQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
