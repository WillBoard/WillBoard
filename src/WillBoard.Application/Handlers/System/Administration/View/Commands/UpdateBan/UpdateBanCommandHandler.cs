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

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateBan
{
    public class UpdateBanCommandHandler : IRequestHandler<UpdateBanCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBanRepository _banRepository;
        private readonly IBanCache _banCache;

        public UpdateBanCommandHandler(AccountManager accountManager, IBanRepository banRepository, IBanCache banCache)
        {
            _accountManager = accountManager;
            _banRepository = banRepository;
            _banCache = banCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateBanCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var requestAccount = _accountManager.GetAccount();

            if (requestAccount.Type != AccountType.Administrator)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var ban = await _banCache.GetSystemAsync(request.BanId);
            if (ban is null || ban.BoardId is not null)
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

            var exclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.ExclusionIpNumberCollection);

            var banUpdate = new Ban()
            {
                BanId = ban.BanId,
                Expiration = request.Expiration,
                Appeal = request.Appeal,

                IpVersion = request.IpVersion,
                IpNumberFrom = ipNumberFrom,
                IpNumberTo = ipNumberTo,

                ExclusionIpNumberCollection = exclusionIpNumberCollection,

                Reason = request.Reason,
                Note = request.Note
            };

            await _banRepository.UpdateAsync(banUpdate);

            await _banCache.RemoveSystemAsync(ban.BanId);
            await _banCache.PurgeSystemUnexpiredCollectionAsync();
            await _banCache.PurgeSystemCollectionAsync();

            return Status<InternalError>.SuccessStatus();
        }
    }
}
