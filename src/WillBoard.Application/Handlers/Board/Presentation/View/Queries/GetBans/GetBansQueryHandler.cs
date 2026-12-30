using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetBans
{
    public class GetBansQueryHandler : IRequestHandler<GetBansQueryHandlerRequest, Result<GetBansQueryHandlerResponse, InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IBanCache _banCache;
        private readonly IBanAppealCache _banAppealCache;

        public GetBansQueryHandler(IpManager ipManager, BoardManager boardManager, IDateTimeProvider dateTimeProvider, IBanCache banCache, IBanAppealCache banAppealCache)
        {
            _ipManager = ipManager;
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _banCache = banCache;
            _banAppealCache = banAppealCache;
        }

        public async ValueTask<Result<GetBansQueryHandlerResponse, InternalError>> Handle(GetBansQueryHandlerRequest request, CancellationToken cancellationToken)
        {
            var ipVersion = _ipManager.GetIpVersion();
            var ipNumber = _ipManager.GetIpNumber();

            var board = _boardManager.GetBoard();

            var banCollection = await _banCache.GetSystemUnexpiredCollectionAsync(ipVersion, ipNumber);

            var banBoardCollection = await _banCache.GetBoardUnexpiredCollectionAsync(board.BoardId, ipVersion, ipNumber);

            var activeBanCollection = banCollection.Where(b => (b.Expiration is null || b.Expiration > _dateTimeProvider.UtcNow) && b.ExclusionIpNumberCollection.Contains(ipNumber) == false);
            var activeBanBoardCollection = banBoardCollection.Where(b => (b.Expiration is null || b.Expiration > _dateTimeProvider.UtcNow) && b.ExclusionIpNumberCollection.Contains(ipNumber) == false);

            var banDictionary = new Dictionary<WillBoard.Core.Entities.Ban, BanAppeal>();

            foreach (var activeBan in activeBanCollection)
            {
                var banAppealCollection = await _banAppealCache.GetSystemBanCollectionAsync(activeBan.BanId);
                var banAppeal = banAppealCollection.FirstOrDefault(ba => ba.IpVersion == ipVersion && ba.IpNumber == ipNumber);
                banDictionary.Add(activeBan, banAppeal);
            }

            foreach (var activeBanBoard in activeBanBoardCollection)
            {
                var banAppealCollection = await _banAppealCache.GetBoardBanCollectionAsync(board.BoardId, activeBanBoard.BanId);
                var banAppeal = banAppealCollection.FirstOrDefault(ba => ba.IpVersion == ipVersion && ba.IpNumber == ipNumber);
                banDictionary.Add(activeBanBoard, banAppeal);
            }

            var getBansViewModel = new GetBansViewModel()
            {
                BanDictionary = banDictionary
            };

            var response = new GetBansQueryHandlerResponse()
            {
                PageViewModel = getBansViewModel
            };

            return Result<GetBansQueryHandlerResponse, InternalError>.ValueResult(response);
        }
    }
}
