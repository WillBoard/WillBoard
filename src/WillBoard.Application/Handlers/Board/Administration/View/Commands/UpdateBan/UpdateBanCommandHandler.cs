using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateBan
{
    public class UpdateBanCommandHandler : IRequestHandler<UpdateBanCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanRepository _banRepository;
        private readonly IBoardCache _boardCache;
        private readonly IBanCache _banCache;

        public UpdateBanCommandHandler(AccountManager accountManager, IBanRepository banRepository, IBoardCache boardCache, IBanCache banCache)
        {
            _accountManager = accountManager;
            _banRepository = banRepository;
            _boardCache = boardCache;
            _banCache = banCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateBanCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);
            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBanUpdate) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetBoardAsync(request.BoardId, request.BanId);
            if (ban is null || ban.BoardId != request.BoardId)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (request.IpVersion == IpVersion.None)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpVersion));
            }

            if (UInt128.TryParse(request.IpNumberFrom, out UInt128 ipNumberFrom) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumberFrom));
            }

            if (UInt128.TryParse(request.IpNumberTo, out UInt128 ipNumberTo) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumberTo));
            }

            if (request.IpVersion == IpVersion.IpVersion4 && ipNumberFrom > UInt32.MaxValue)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumberFrom));
            }

            if (request.IpVersion == IpVersion.IpVersion4 && ipNumberTo > UInt32.MaxValue)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumberTo));
            }

            if (ipNumberFrom > ipNumberTo)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorInvalidIpNumberTo));
            }

            var banUpdate = new Ban()
            {
                BanId = ban.BanId,
                BoardId = ban.BoardId,
                Expiration = request.Expiration,
                Appeal = request.Appeal,

                IpVersion = request.IpVersion,
                IpNumberFrom = ipNumberFrom,
                IpNumberTo = ipNumberTo,

                ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.ExclusionIpNumberCollection),

                Reason = request.Reason,
                Note = request.Note
            };

            await _banRepository.UpdateAsync(banUpdate);

            await _banCache.RemoveBoardAsync(board.BoardId, ban.BanId);
            await _banCache.PurgeBoardUnexpiredCollectionAsync(board.BoardId);
            await _banCache.PurgeBoardCollectionAsync(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
