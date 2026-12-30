using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetIp
{
    public class GetIpQueryHandler : IRequestHandler<GetIpQueryHandlerRequest, Result<GetIpQueryHandlerResponse, InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IIpService _ipService;

        public GetIpQueryHandler(AccountManager accountManager, IBoardCache boardCache, IPostCache postCache, IIpService ipService)
        {
            _accountManager = accountManager;
            _boardCache = boardCache;
            _postCache = postCache;
            _ipService = ipService;
        }

        public async ValueTask<Result<GetIpQueryHandlerResponse, InternalError>> Handle(GetIpQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Result<GetIpQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Result<GetIpQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            if (UInt128.TryParse(request.IpNumber, out UInt128 ipNumber) == false)
            {
                return Result<GetIpQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionIpRead) == false)
            {
                return Result<GetIpQueryHandlerResponse, InternalError>.ErrorResult(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var postCollection = await _postCache.GetAdaptedCollectionAsync(board);

            var ipPostCollection = postCollection.Where(p => p.IpVersion == request.IpVersion && p.IpNumber == ipNumber).OrderByDescending(p => p.PostId);

            var ipAddress = IpConversionUtility.IpNumberToIpAddress(request.IpVersion, ipNumber);
            var dnsHostName = await _ipService.GetDnsHostNameAsync(ipAddress);

            var country = await _ipService.GetCountryIpAsync(request.IpVersion, ipNumber);

            var getIpViewModel = new GetIpViewModel()
            {
                PostCollection = ipPostCollection,
                IpVersion = request.IpVersion,
                IpNumber = ipNumber,
                Dns = dnsHostName,
                Country = country
            };

            var response = new GetIpQueryHandlerResponse()
            {
                PageViewModel = getIpViewModel
            };

            return Result<GetIpQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
