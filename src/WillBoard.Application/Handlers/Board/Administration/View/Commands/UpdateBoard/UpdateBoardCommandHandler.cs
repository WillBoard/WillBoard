using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateBoard
{
    public class UpdateBoardCommandHandler : IRequestHandler<UpdateBoardCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IBoardRepository _boardRepository;
        private readonly IBoardCache _boardCache;
        private readonly IPostCache _postCache;
        private readonly IBlockListCache _blockListCache;

        public UpdateBoardCommandHandler(AccountManager accountManager, IBoardRepository boardRepository, IBoardCache boardCache, IPostCache postCache, IBlockListCache blockListCache)
        {
            _accountManager = accountManager;
            _boardRepository = boardRepository;
            _boardCache = boardCache;
            _postCache = postCache;
            _blockListCache = blockListCache;
        }

        public async ValueTask<Status<InternalError>> Handle(UpdateBoardCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var board = await _boardCache.GetAsync(request.BoardId);
            if (board is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(404, TranslationKey.ErrorNotFound));
            }

            if (_accountManager.CheckPermission(request.BoardId, a => a.PermissionBoardUpdate) == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(403, TranslationKey.ErrorForbidden));
            }

            var boardUpdate = new Core.Entities.Board(request.BoardId)
            {
                Name = request.Name,

                Availability = request.Availability,

                Type = request.Type,
                TypeGroupCollection = ArrayConversionUtility.DeserializeString(request.TypeGroupCollection),

                Accessibility = request.Accessibility,
                AccessibilityPassword = request.AccessibilityPassword,
                AccessibilityIpVersion4NumberCollection = ArrayConversionUtility.DeserializeUInt32(request.AccessibilityIpVersion4NumberCollection),
                AccessibilityIpVersion6NumberCollection = ArrayConversionUtility.DeserializeUInt128(request.AccessibilityIpVersion6NumberCollection),

                Visibility = request.Visibility,

                Anonymous = request.Anonymous,
                Language = request.Language,
                TimeZone = request.TimeZone,

                OnlineCounterAvailability = request.OnlineCounterAvailability,

                CssThemeCollection = ArrayConversionUtility.DeserializeCssTheme(request.CssThemeCollection),

                CssInline = request.CssInline,
                CssExternalCollection = ArrayConversionUtility.DeserializeString(request.CssExternalCollection),

                JsInline = request.JsInline,
                JsExternalCollection = ArrayConversionUtility.DeserializeString(request.JsExternalCollection),

                InformationAside = request.InformationAside,
                InformationHeader = request.InformationHeader,
                InformationFooter = request.InformationFooter,

                MarkupStaticCustomCollection = ArrayConversionUtility.DeserializeMarkupCustom(request.MarkupStaticCustomCollection),
                MarkupDynamicCustomCollection = ArrayConversionUtility.DeserializeMarkupCustom(request.MarkupDynamicCustomCollection),

                UserIdRequirement = request.UserIdRequirement,
                CountryRequirement = request.CountryRequirement,

                PageMaximum = request.PageMaximum,
                PageThreadMaximum = request.PageThreadMaximum,

                PostAvailability = request.PostAvailability,

                ThreadReplyPreviewMaximum = request.ThreadReplyPreviewMaximum,
                ThreadPinReplyPreviewMaximum = request.ThreadPinReplyPreviewMaximum,

                ThreadBumpLockReplyMaximum = request.ThreadBumpLockReplyMaximum,
                ThreadBumpLockTimeMaximum = request.ThreadBumpLockTimeMaximum,

                ThreadExcessiveTimeMaximum = request.ThreadExcessiveTimeMaximum,

                ReplyFieldNameAvailability = request.ReplyFieldNameAvailability,
                ReplyFieldNameRequirement = request.ReplyFieldNameRequirement,
                ReplyFieldNameLengthMinimum = request.ReplyFieldNameLengthMinimum,
                ReplyFieldNameLengthMaximum = request.ReplyFieldNameLengthMaximum,
                ThreadFieldNameAvailability = request.ThreadFieldNameAvailability,
                ThreadFieldNameRequirement = request.ThreadFieldNameRequirement,
                ThreadFieldNameLengthMinimum = request.ThreadFieldNameLengthMinimum,
                ThreadFieldNameLengthMaximum = request.ThreadFieldNameLengthMaximum,

                ReplyFieldEmailAvailability = request.ReplyFieldEmailAvailability,
                ReplyFieldEmailRequirement = request.ReplyFieldEmailRequirement,
                ReplyFieldEmailLengthMinimum = request.ReplyFieldEmailLengthMinimum,
                ReplyFieldEmailLengthMaximum = request.ReplyFieldEmailLengthMaximum,
                ThreadFieldEmailAvailability = request.ThreadFieldEmailAvailability,
                ThreadFieldEmailRequirement = request.ThreadFieldEmailRequirement,
                ThreadFieldEmailLengthMinimum = request.ThreadFieldEmailLengthMinimum,
                ThreadFieldEmailLengthMaximum = request.ThreadFieldEmailLengthMaximum,

                ReplyFieldSubjectAvailability = request.ReplyFieldSubjectAvailability,
                ReplyFieldSubjectRequirement = request.ReplyFieldSubjectRequirement,
                ReplyFieldSubjectLengthMinimum = request.ReplyFieldSubjectLengthMinimum,
                ReplyFieldSubjectLengthMaximum = request.ReplyFieldSubjectLengthMaximum,
                ThreadFieldSubjectAvailability = request.ThreadFieldSubjectAvailability,
                ThreadFieldSubjectRequirement = request.ThreadFieldSubjectRequirement,
                ThreadFieldSubjectLengthMinimum = request.ThreadFieldSubjectLengthMinimum,
                ThreadFieldSubjectLengthMaximum = request.ThreadFieldSubjectLengthMaximum,

                ReplyFieldMessageAvailability = request.ReplyFieldMessageAvailability,
                ReplyFieldMessageRequirement = request.ReplyFieldMessageRequirement,
                ReplyFieldMessageLengthMinimum = request.ReplyFieldMessageLengthMinimum,
                ReplyFieldMessageLengthMaximum = request.ReplyFieldMessageLengthMaximum,
                ReplyFieldMessageLineMaximum = request.ReplyFieldMessageLineMaximum,
                ReplyFieldMessageLinkMaximum = request.ReplyFieldMessageLinkMaximum,
                ReplyFieldMessageMentionMaximum = request.ReplyFieldMessageMentionMaximum,
                ThreadFieldMessageAvailability = request.ThreadFieldMessageAvailability,
                ThreadFieldMessageRequirement = request.ThreadFieldMessageRequirement,
                ThreadFieldMessageLengthMinimum = request.ThreadFieldMessageLengthMinimum,
                ThreadFieldMessageLengthMaximum = request.ThreadFieldMessageLengthMaximum,
                ThreadFieldMessageLineMaximum = request.ThreadFieldMessageLineMaximum,
                ThreadFieldMessageLinkMaximum = request.ThreadFieldMessageLinkMaximum,
                ThreadFieldMessageMentionMaximum = request.ThreadFieldMessageMentionMaximum,

                ReplyFieldFileAvailability = request.ReplyFieldFileAvailability,
                ReplyFieldFileRequirement = request.ReplyFieldFileRequirement,
                ReplyFieldFileSizeMinimum = request.ReplyFieldFileSizeMinimum,
                ReplyFieldFileSizeMaximum = request.ReplyFieldFileSizeMaximum,
                ReplyFieldFileOriginality = request.ReplyFieldFileOriginality,
                ReplyFieldFileTypeCollection = ArrayConversionUtility.DeserializeString(request.ReplyFieldFileTypeCollection),
                ReplyFieldFileImageWidthMinimum = request.ReplyFieldFileImageWidthMinimum,
                ReplyFieldFileImageWidthMaximum = request.ReplyFieldFileImageWidthMaximum,
                ReplyFieldFileImageHeightMinimum = request.ReplyFieldFileImageHeightMinimum,
                ReplyFieldFileImageHeightMaximum = request.ReplyFieldFileImageHeightMaximum,
                ReplyFieldFileVideoWidthMinimum = request.ReplyFieldFileVideoWidthMinimum,
                ReplyFieldFileVideoWidthMaximum = request.ReplyFieldFileVideoWidthMaximum,
                ReplyFieldFileVideoHeightMaximum = request.ReplyFieldFileVideoHeightMaximum,
                ReplyFieldFileVideoHeightMinimum = request.ReplyFieldFileVideoHeightMinimum,
                ReplyFieldFileVideoDurationMinimum = request.ReplyFieldFileVideoDurationMinimum,
                ReplyFieldFileVideoDurationMaximum = request.ReplyFieldFileVideoDurationMaximum,
                ReplyFieldFileAudioDurationMinimum = request.ReplyFieldFileAudioDurationMinimum,
                ReplyFieldFileAudioDurationMaximum = request.ReplyFieldFileAudioDurationMaximum,
                ReplyFilePreviewWidthMaximum = request.ReplyFilePreviewWidthMaximum,
                ReplyFilePreviewHeightMaximum = request.ReplyFilePreviewHeightMaximum,
                ThreadFieldFileAvailability = request.ThreadFieldFileAvailability,
                ThreadFieldFileRequirement = request.ThreadFieldFileRequirement,
                ThreadFieldFileSizeMinimum = request.ThreadFieldFileSizeMinimum,
                ThreadFieldFileSizeMaximum = request.ThreadFieldFileSizeMaximum,
                ThreadFieldFileOriginality = request.ThreadFieldFileOriginality,
                ThreadFieldFileTypeCollection = ArrayConversionUtility.DeserializeString(request.ThreadFieldFileTypeCollection),
                ThreadFieldFileImageWidthMinimum = request.ThreadFieldFileImageWidthMinimum,
                ThreadFieldFileImageWidthMaximum = request.ThreadFieldFileImageWidthMaximum,
                ThreadFieldFileImageHeightMinimum = request.ThreadFieldFileImageHeightMinimum,
                ThreadFieldFileImageHeightMaximum = request.ThreadFieldFileImageHeightMaximum,
                ThreadFieldFileVideoWidthMinimum = request.ThreadFieldFileVideoWidthMinimum,
                ThreadFieldFileVideoWidthMaximum = request.ThreadFieldFileVideoWidthMaximum,
                ThreadFieldFileVideoHeightMaximum = request.ThreadFieldFileVideoHeightMaximum,
                ThreadFieldFileVideoHeightMinimum = request.ThreadFieldFileVideoHeightMinimum,
                ThreadFieldFileVideoDurationMinimum = request.ThreadFieldFileVideoDurationMinimum,
                ThreadFieldFileVideoDurationMaximum = request.ThreadFieldFileVideoDurationMaximum,
                ThreadFieldFileAudioDurationMinimum = request.ThreadFieldFileAudioDurationMinimum,
                ThreadFieldFileAudioDurationMaximum = request.ThreadFieldFileAudioDurationMaximum,
                ThreadFilePreviewWidthMaximum = request.ThreadFilePreviewWidthMaximum,
                ThreadFilePreviewHeightMaximum = request.ThreadFilePreviewHeightMaximum,

                ReplyFieldOptionSpoilerAvailability = request.ReplyFieldOptionSpoilerAvailability,
                ReplyFieldOptionSageAvailability = request.ReplyFieldOptionSageAvailability,

                ThreadFieldOptionSpoilerAvailability = request.ThreadFieldOptionSpoilerAvailability,
                ThreadFieldOptionSageAvailability = request.ThreadFieldOptionSageAvailability,
                ThreadFieldOptionUserIdAvailability = request.ThreadFieldOptionUserIdAvailability,
                ThreadFieldOptionCountryAvailability = request.ThreadFieldOptionCountryAvailability,

                ReplyFieldPasswordAvailability = request.ReplyFieldPasswordAvailability,
                ReplyFieldPasswordRequirement = request.ReplyFieldPasswordRequirement,
                ReplyFieldPasswordLengthMinimum = request.ReplyFieldPasswordLengthMinimum,
                ReplyFieldPasswordLengthMaximum = request.ReplyFieldPasswordLengthMaximum,
                ThreadFieldPasswordAvailability = request.ThreadFieldPasswordAvailability,
                ThreadFieldPasswordRequirement = request.ThreadFieldPasswordRequirement,
                ThreadFieldPasswordLengthMinimum = request.ThreadFieldPasswordLengthMinimum,
                ThreadFieldPasswordLengthMaximum = request.ThreadFieldPasswordLengthMaximum,

                ReplyTimeMinimum = request.ReplyTimeMinimum,
                ThreadTimeMinimum = request.ThreadTimeMinimum,

                ReplyDeleteAvailability = request.ReplyDeleteAvailability,
                ReplyDeleteTimeMinimum = request.ReplyDeleteTimeMinimum,
                ReplyDeleteTimeMaximum = request.ReplyDeleteTimeMaximum,
                ThreadDeleteAvailability = request.ThreadDeleteAvailability,
                ThreadDeleteTimeMinimum = request.ThreadDeleteTimeMinimum,
                ThreadDeleteTimeMaximum = request.ThreadDeleteTimeMaximum,

                ReplyFileDeleteAvailability = request.ReplyFileDeleteAvailability,
                ReplyFileDeleteTimeMinimum = request.ReplyFileDeleteTimeMinimum,
                ReplyFileDeleteTimeMaximum = request.ReplyFileDeleteTimeMaximum,
                ThreadFileDeleteAvailability = request.ThreadFileDeleteAvailability,
                ThreadFileDeleteTimeMinimum = request.ThreadFileDeleteTimeMinimum,
                ThreadFileDeleteTimeMaximum = request.ThreadFileDeleteTimeMaximum,

                ReportBoardAvailability = request.ReportBoardAvailability,
                ReportBoardLengthMinimum = request.ReportBoardLengthMinimum,
                ReportBoardLengthMaximum = request.ReportBoardLengthMaximum,
                ReportBoardIpMaximum = request.ReportBoardIpMaximum,
                ReportBoardTimeMinimum = request.ReportBoardTimeMinimum,

                CountryIpVersion4BlockAvailability = request.CountryIpVersion4BlockAvailability,
                CountryIpVersion4BlockCollection = ArrayConversionUtility.DeserializeString(request.CountryIpVersion4BlockCollection),
                CountryIpVersion4ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt32(request.CountryIpVersion4ExclusionIpNumberCollection),

                CountryIpVersion6BlockAvailability = request.CountryIpVersion6BlockAvailability,
                CountryIpVersion6BlockCollection = ArrayConversionUtility.DeserializeString(request.CountryIpVersion6BlockCollection),
                CountryIpVersion6ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.CountryIpVersion6ExclusionIpNumberCollection),

                BadIpVersion4BlockAvailability = request.BadIpVersion4BlockAvailability,
                BadIpVersion4BlockExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt32(request.BadIpVersion4BlockExclusionIpNumberCollection),

                BadIpVersion6BlockAvailability = request.BadIpVersion6BlockAvailability,
                BadIpVersion6BlockExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.BadIpVersion6BlockExclusionIpNumberCollection),

                DnsBlockListIpVersion4Availability = request.DnsBlockListIpVersion4Availability,
                DnsBlockListIpVersion4Cache = request.DnsBlockListIpVersion4Cache,
                DnsBlockListIpVersion4Collection = ArrayConversionUtility.DeserializeBlockList(request.DnsBlockListIpVersion4Collection),
                DnsBlockListIpVersion4ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt32(request.DnsBlockListIpVersion4ExclusionIpNumberCollection),

                DnsBlockListIpVersion6Availability = request.DnsBlockListIpVersion6Availability,
                DnsBlockListIpVersion6Cache = request.DnsBlockListIpVersion6Cache,
                DnsBlockListIpVersion6Collection = ArrayConversionUtility.DeserializeBlockList(request.DnsBlockListIpVersion6Collection),
                DnsBlockListIpVersion6ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.DnsBlockListIpVersion6ExclusionIpNumberCollection),

                ApiBlockListIpVersion4Availability = request.ApiBlockListIpVersion4Availability,
                ApiBlockListIpVersion4Cache = request.ApiBlockListIpVersion4Cache,
                ApiBlockListIpVersion4Collection = ArrayConversionUtility.DeserializeBlockList(request.ApiBlockListIpVersion4Collection),
                ApiBlockListIpVersion4ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt32(request.ApiBlockListIpVersion4ExclusionIpNumberCollection),

                ApiBlockListIpVersion6Availability = request.ApiBlockListIpVersion6Availability,
                ApiBlockListIpVersion6Cache = request.ApiBlockListIpVersion6Cache,
                ApiBlockListIpVersion6Collection = ArrayConversionUtility.DeserializeBlockList(request.ApiBlockListIpVersion6Collection),
                ApiBlockListIpVersion6ExclusionIpNumberCollection = ArrayConversionUtility.DeserializeUInt128(request.ApiBlockListIpVersion6ExclusionIpNumberCollection),

                FieldVerificationType = request.FieldVerificationType,

                VerificationPublicKey = request.VerificationPublicKey,
                VerificationSecretKey = request.VerificationSecretKey,

                ReplyFieldVerificationMode = request.ReplyFieldVerificationMode,
                ReplyFieldVerificationLocalTime = request.ReplyFieldVerificationLocalTime,
                ThreadFieldVerificationMode = request.ThreadFieldVerificationMode,
                ThreadFieldVerificationLocalTime = request.ThreadFieldVerificationLocalTime,

                SynchronizationThreadAvailability = request.SynchronizationThreadAvailability,
                SynchronizationBoardAvailability = request.SynchronizationBoardAvailability,

                SearchAvailability = request.SearchAvailability,
                CatalogAvailability = request.CatalogAvailability,

                AnonymizationAvailability = request.AnonymizationAvailability,
                AnonymizationTimeMaximum = request.AnonymizationTimeMaximum,
            };

            await _boardRepository.UpdateAsync(boardUpdate);

            await _boardCache.RemoveCollectionAsync();
            await _postCache.PurgeAdaptedCollectionAsync(board.BoardId);
            await _blockListCache.PurgeBoardDnsBlockListIpVersion4Async(board.BoardId);
            await _blockListCache.PurgeBoardDnsBlockListIpVersion6Async(board.BoardId);
            await _blockListCache.PurgeBoardApiBlockListIpVersion4Async(board.BoardId);
            await _blockListCache.PurgeBoardApiBlockListIpVersion6Async(board.BoardId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
