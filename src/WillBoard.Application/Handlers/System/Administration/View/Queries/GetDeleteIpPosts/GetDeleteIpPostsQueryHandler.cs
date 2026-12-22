using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteIpPosts
{
    public class GetDeleteIpPostsQueryHandler : IRequestHandler<GetDeleteIpPostsQueryHandlerRequest, Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;

        public GetDeleteIpPostsQueryHandler(AccountManager accountManager, IBoardCache boardCache)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
        }

        public async ValueTask<Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>> Handle(GetDeleteIpPostsQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            if (UInt128.TryParse(request.IpNumber, out UInt128 ipNumber) == false)
            {
                return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
            }

            var getDeleteIpPostsViewModel = new GetDeleteIpPostsViewModel()
            {
                IpVersion = request.IpVersion,
                IpNumber = ipNumber
            };

            var response = new GetDeleteIpPostsQueryHandlerResponse()
            {
                PageViewModel = getDeleteIpPostsViewModel
            };

            return Result<GetDeleteIpPostsQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
