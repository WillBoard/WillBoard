using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.CreateBan
{
    public class CreateBanCommandHandler : IRequestHandler<CreateBanCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IBanRepository _banRepository;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;

        public CreateBanCommandHandler(AccountManager accountManager, IDateTimeProvider dateTimeProvider, IBanRepository banRepository, IBoardCache boardCache, IBanCache banCache)
        {
            _accountManager = accountManager;
            _dateTimeProvider = dateTimeProvider;
            _banRepository = banRepository;
            _boardCache = boardCache;
            _banCache = banCache;
        }

        public async ValueTask<Status<InternalError>> Handle(CreateBanCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);

            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanCreate) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            var ban = new Ban()
            {
                BanId = Guid.NewGuid(),
                BoardId = request.BoardId,
                Creation = _dateTimeProvider.UtcNow,
                IpVersion = request.IpVersion
            };

            if (ban.IpVersion == IpVersion.IpVersion4)
            {
                if (UInt32.TryParse(request.IpNumber, out UInt32 ipNumber) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
                }

                if (request.Cidr > 32)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var ipNumberRangeArray = IpRangeUtility.IpVersion4NumberWithCidrToRange(ipNumber, request.Cidr);
                ban.IpNumberFrom = ipNumberRangeArray[0];
                ban.IpNumberTo = ipNumberRangeArray[1];
            }

            if (ban.IpVersion == IpVersion.IpVersion6)
            {
                if (UInt128.TryParse(request.IpNumber, out UInt128 ipNumber) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumber));
                }

                if (request.Cidr > 128)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var ipNumberRangeArray = IpRangeUtility.IpVersion6NumberWithCidrToRange(ipNumber, request.Cidr);
                ban.IpNumberFrom = ipNumberRangeArray[0];
                ban.IpNumberTo = ipNumberRangeArray[1];
            }

            ban.ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.ExclusionIpNumberCollection);

            ban.Expiration = request.Expiration;
            ban.Appeal = request.Appeal;
            ban.Reason = request.Reason;
            ban.Note = request.Note;

            await _banRepository.CreateAsync(ban);

            await _banCache.RemoveBoardAsync(board.BoardId, ban.BanId);
            await _banCache.PurgeBoardUnexpiredCollectionAsync(board.BoardId);
            await _banCache.PurgeBoardCollectionAsync(board.BoardId);
            await _banCache.RemoveBoardCountAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
