using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.UpdateBoard
{
    public class UpdateBoardCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public string Name { get; set; }

        public bool Availability { get; set; }

        public BoardType Type { get; set; }
        public string TypeGroupCollection { get; set; }

        public BoardAccessibility Accessibility { get; set; }
        public string AccessibilityPassword { get; set; }
        public string AccessibilityIpVersion4NumberCollection { get; set; }
        public string AccessibilityIpVersion6NumberCollection { get; set; }

        public BoardVisibility Visibility { get; set; }

        public string Anonymous { get; set; }
        public string Language { get; set; }
        public string TimeZone { get; set; }

        public bool OnlineCounterAvailability { get; set; }

        public string CssThemeCollection { get; set; }

        public string CssInline { get; set; }
        public string CssExternalCollection { get; set; }

        public string JsInline { get; set; }
        public string JsExternalCollection { get; set; }

        public string InformationAside { get; set; }
        public string InformationHeader { get; set; }
        public string InformationFooter { get; set; }

        public string MarkupStaticCustomCollection { get; set; }
        public string MarkupDynamicCustomCollection { get; set; }

        public bool UserIdRequirement { get; set; }
        public bool CountryRequirement { get; set; }

        public int PageMaximum { get; set; }
        public int PageThreadMaximum { get; set; }

        public bool PostAvailability { get; set; }

        public int ThreadReplyPreviewMaximum { get; set; }
        public int ThreadPinReplyPreviewMaximum { get; set; }

        public int ThreadBumpLockReplyMaximum { get; set; }
        public int ThreadBumpLockTimeMaximum { get; set; }

        public int ThreadExcessiveTimeMaximum { get; set; }

        public bool ReplyFieldNameAvailability { get; set; }
        public bool ReplyFieldNameRequirement { get; set; }
        public int ReplyFieldNameLengthMinimum { get; set; }
        public int ReplyFieldNameLengthMaximum { get; set; }
        public bool ThreadFieldNameAvailability { get; set; }
        public bool ThreadFieldNameRequirement { get; set; }
        public int ThreadFieldNameLengthMinimum { get; set; }
        public int ThreadFieldNameLengthMaximum { get; set; }

        public bool ReplyFieldEmailAvailability { get; set; }
        public bool ReplyFieldEmailRequirement { get; set; }
        public int ReplyFieldEmailLengthMinimum { get; set; }
        public int ReplyFieldEmailLengthMaximum { get; set; }
        public bool ThreadFieldEmailAvailability { get; set; }
        public bool ThreadFieldEmailRequirement { get; set; }
        public int ThreadFieldEmailLengthMinimum { get; set; }
        public int ThreadFieldEmailLengthMaximum { get; set; }

        public bool ReplyFieldSubjectAvailability { get; set; }
        public bool ReplyFieldSubjectRequirement { get; set; }
        public int ReplyFieldSubjectLengthMinimum { get; set; }
        public int ReplyFieldSubjectLengthMaximum { get; set; }
        public bool ThreadFieldSubjectAvailability { get; set; }
        public bool ThreadFieldSubjectRequirement { get; set; }
        public int ThreadFieldSubjectLengthMinimum { get; set; }
        public int ThreadFieldSubjectLengthMaximum { get; set; }

        public bool ReplyFieldMessageAvailability { get; set; }
        public bool ReplyFieldMessageRequirement { get; set; }
        public int ReplyFieldMessageLengthMinimum { get; set; }
        public int ReplyFieldMessageLengthMaximum { get; set; }
        public int ReplyFieldMessageLineMaximum { get; set; }
        public int ReplyFieldMessageLinkMaximum { get; set; }
        public int ReplyFieldMessageMentionMaximum { get; set; }
        public bool ThreadFieldMessageAvailability { get; set; }
        public bool ThreadFieldMessageRequirement { get; set; }
        public int ThreadFieldMessageLengthMinimum { get; set; }
        public int ThreadFieldMessageLengthMaximum { get; set; }
        public int ThreadFieldMessageLineMaximum { get; set; }
        public int ThreadFieldMessageLinkMaximum { get; set; }
        public int ThreadFieldMessageMentionMaximum { get; set; }

        public bool ReplyFieldFileAvailability { get; set; }
        public bool ReplyFieldFileRequirement { get; set; }
        public long ReplyFieldFileSizeMinimum { get; set; }
        public long ReplyFieldFileSizeMaximum { get; set; }
        public bool ReplyFieldFileOriginality { get; set; }
        public string ReplyFieldFileTypeCollection { get; set; }
        public int ReplyFieldFileImageWidthMinimum { get; set; }
        public int ReplyFieldFileImageWidthMaximum { get; set; }
        public int ReplyFieldFileImageHeightMinimum { get; set; }
        public int ReplyFieldFileImageHeightMaximum { get; set; }
        public int ReplyFieldFileVideoWidthMinimum { get; set; }
        public int ReplyFieldFileVideoWidthMaximum { get; set; }
        public int ReplyFieldFileVideoHeightMaximum { get; set; }
        public int ReplyFieldFileVideoHeightMinimum { get; set; }
        public int ReplyFieldFileVideoDurationMinimum { get; set; }
        public int ReplyFieldFileVideoDurationMaximum { get; set; }
        public int ReplyFieldFileAudioDurationMinimum { get; set; }
        public int ReplyFieldFileAudioDurationMaximum { get; set; }
        public int ReplyFilePreviewWidthMaximum { get; set; }
        public int ReplyFilePreviewHeightMaximum { get; set; }
        public bool ThreadFieldFileAvailability { get; set; }
        public bool ThreadFieldFileRequirement { get; set; }
        public long ThreadFieldFileSizeMinimum { get; set; }
        public long ThreadFieldFileSizeMaximum { get; set; }
        public bool ThreadFieldFileOriginality { get; set; }
        public string ThreadFieldFileTypeCollection { get; set; }
        public int ThreadFieldFileImageWidthMinimum { get; set; }
        public int ThreadFieldFileImageWidthMaximum { get; set; }
        public int ThreadFieldFileImageHeightMinimum { get; set; }
        public int ThreadFieldFileImageHeightMaximum { get; set; }
        public int ThreadFieldFileVideoWidthMinimum { get; set; }
        public int ThreadFieldFileVideoWidthMaximum { get; set; }
        public int ThreadFieldFileVideoHeightMaximum { get; set; }
        public int ThreadFieldFileVideoHeightMinimum { get; set; }
        public int ThreadFieldFileVideoDurationMinimum { get; set; }
        public int ThreadFieldFileVideoDurationMaximum { get; set; }
        public int ThreadFieldFileAudioDurationMinimum { get; set; }
        public int ThreadFieldFileAudioDurationMaximum { get; set; }
        public int ThreadFilePreviewWidthMaximum { get; set; }
        public int ThreadFilePreviewHeightMaximum { get; set; }

        public bool ReplyFieldOptionSpoilerAvailability { get; set; }
        public bool ReplyFieldOptionSageAvailability { get; set; }

        public bool ThreadFieldOptionSpoilerAvailability { get; set; }
        public bool ThreadFieldOptionSageAvailability { get; set; }
        public bool ThreadFieldOptionUserIdAvailability { get; set; }
        public bool ThreadFieldOptionCountryAvailability { get; set; }

        public bool ReplyFieldPasswordAvailability { get; set; }
        public bool ReplyFieldPasswordRequirement { get; set; }
        public int ReplyFieldPasswordLengthMinimum { get; set; }
        public int ReplyFieldPasswordLengthMaximum { get; set; }
        public bool ThreadFieldPasswordAvailability { get; set; }
        public bool ThreadFieldPasswordRequirement { get; set; }
        public int ThreadFieldPasswordLengthMinimum { get; set; }
        public int ThreadFieldPasswordLengthMaximum { get; set; }

        public int ReplyTimeMinimum { get; set; }
        public int ThreadTimeMinimum { get; set; }

        public bool ReplyDeleteAvailability { get; set; }
        public int ReplyDeleteTimeMinimum { get; set; }
        public int ReplyDeleteTimeMaximum { get; set; }
        public bool ThreadDeleteAvailability { get; set; }
        public int ThreadDeleteTimeMinimum { get; set; }
        public int ThreadDeleteTimeMaximum { get; set; }

        public bool ReplyFileDeleteAvailability { get; set; }
        public int ReplyFileDeleteTimeMinimum { get; set; }
        public int ReplyFileDeleteTimeMaximum { get; set; }
        public bool ThreadFileDeleteAvailability { get; set; }
        public int ThreadFileDeleteTimeMinimum { get; set; }
        public int ThreadFileDeleteTimeMaximum { get; set; }

        public bool ReportBoardAvailability { get; set; }
        public int ReportBoardLengthMinimum { get; set; }
        public int ReportBoardLengthMaximum { get; set; }
        public int ReportBoardIpMaximum { get; set; }
        public int ReportBoardTimeMinimum { get; set; }

        public bool CountryIpVersion4BlockAvailability { get; set; }
        public string CountryIpVersion4BlockCollection { get; set; }
        public string CountryIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool CountryIpVersion6BlockAvailability { get; set; }
        public string CountryIpVersion6BlockCollection { get; set; }
        public string CountryIpVersion6ExclusionIpNumberCollection { get; set; }

        public bool BadIpVersion4BlockAvailability { get; set; }
        public string BadIpVersion4BlockExclusionIpNumberCollection { get; set; }

        public bool BadIpVersion6BlockAvailability { get; set; }
        public string BadIpVersion6BlockExclusionIpNumberCollection { get; set; }

        public bool DnsBlockListIpVersion4Availability { get; set; }
        public bool DnsBlockListIpVersion4Cache { get; set; }
        public string DnsBlockListIpVersion4Collection { get; set; }
        public string DnsBlockListIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool DnsBlockListIpVersion6Availability { get; set; }
        public bool DnsBlockListIpVersion6Cache { get; set; }
        public string DnsBlockListIpVersion6Collection { get; set; }
        public string DnsBlockListIpVersion6ExclusionIpNumberCollection { get; set; }

        public bool ApiBlockListIpVersion4Availability { get; set; }
        public bool ApiBlockListIpVersion4Cache { get; set; }
        public string ApiBlockListIpVersion4Collection { get; set; }
        public string ApiBlockListIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool ApiBlockListIpVersion6Availability { get; set; }
        public bool ApiBlockListIpVersion6Cache { get; set; }
        public string ApiBlockListIpVersion6Collection { get; set; }
        public string ApiBlockListIpVersion6ExclusionIpNumberCollection { get; set; }

        public VerificationType FieldVerificationType { get; set; }

        public string VerificationPublicKey { get; set; }
        public string VerificationSecretKey { get; set; }

        public VerificationMode ReplyFieldVerificationMode { get; set; }
        public int ReplyFieldVerificationLocalTime { get; set; }
        public VerificationMode ThreadFieldVerificationMode { get; set; }
        public int ThreadFieldVerificationLocalTime { get; set; }

        public bool SynchronizationThreadAvailability { get; set; }
        public bool SynchronizationBoardAvailability { get; set; }

        public bool SearchAvailability { get; set; }
        public bool CatalogAvailability { get; set; }

        public bool AnonymizationAvailability { get; set; }
        public int AnonymizationTimeMaximum { get; set; }

        public UpdateBoardCommandHandlerRequest()
        {
            BoardId = "";
            Name = "";

            Availability = false;
            PostAvailability = false;

            Type = BoardType.Standard;
            TypeGroupCollection = "";

            Accessibility = BoardAccessibility.Public;
            AccessibilityPassword = "";
            AccessibilityIpVersion4NumberCollection = "";
            AccessibilityIpVersion6NumberCollection = "";

            Visibility = BoardVisibility.Visible;

            Anonymous = "";
            Language = "";
            TimeZone = "";

            OnlineCounterAvailability = false;

            CssThemeCollection = "";

            CssInline = "";
            CssExternalCollection = "";

            JsInline = "";
            JsExternalCollection = "";

            InformationAside = "";
            InformationHeader = "";
            InformationFooter = "";

            MarkupStaticCustomCollection = "";
            MarkupDynamicCustomCollection = "";

            UserIdRequirement = false;
            CountryRequirement = false;

            PageMaximum = 0;
            PageThreadMaximum = 0;

            ThreadReplyPreviewMaximum = 0;
            ThreadPinReplyPreviewMaximum = 0;

            ThreadBumpLockReplyMaximum = 0;
            ThreadBumpLockTimeMaximum = 0;
            ThreadExcessiveTimeMaximum = 0;

            ReplyFieldNameAvailability = false;
            ReplyFieldNameRequirement = false;
            ReplyFieldNameLengthMinimum = 0;
            ReplyFieldNameLengthMaximum = 0;
            ThreadFieldNameAvailability = false;
            ThreadFieldNameRequirement = false;
            ThreadFieldNameLengthMinimum = 0;
            ThreadFieldNameLengthMaximum = 0;

            ReplyFieldEmailAvailability = false;
            ReplyFieldEmailRequirement = false;
            ReplyFieldEmailLengthMinimum = 0;
            ReplyFieldEmailLengthMaximum = 0;
            ThreadFieldEmailAvailability = false;
            ThreadFieldEmailRequirement = false;
            ThreadFieldEmailLengthMinimum = 0;
            ThreadFieldEmailLengthMaximum = 0;

            ReplyFieldSubjectAvailability = false;
            ReplyFieldSubjectRequirement = false;
            ReplyFieldSubjectLengthMinimum = 0;
            ReplyFieldSubjectLengthMaximum = 0;
            ThreadFieldSubjectAvailability = false;
            ThreadFieldSubjectRequirement = false;
            ThreadFieldSubjectLengthMinimum = 0;
            ThreadFieldSubjectLengthMaximum = 0;

            ReplyFieldMessageAvailability = false;
            ReplyFieldMessageRequirement = false;
            ReplyFieldMessageLengthMinimum = 0;
            ReplyFieldMessageLengthMaximum = 0;
            ReplyFieldMessageLineMaximum = 0;
            ReplyFieldMessageLinkMaximum = 0;
            ReplyFieldMessageMentionMaximum = 0;
            ThreadFieldMessageAvailability = false;
            ThreadFieldMessageRequirement = false;
            ThreadFieldMessageLengthMinimum = 0;
            ThreadFieldMessageLengthMaximum = 0;
            ThreadFieldMessageLineMaximum = 0;
            ThreadFieldMessageLinkMaximum = 0;
            ThreadFieldMessageMentionMaximum = 0;

            ReplyFieldFileAvailability = false;
            ReplyFieldFileRequirement = false;
            ReplyFieldFileSizeMinimum = 0;
            ReplyFieldFileSizeMaximum = 0;
            ReplyFieldFileOriginality = false;
            ReplyFieldFileTypeCollection = "";
            ReplyFieldFileImageWidthMinimum = 0;
            ReplyFieldFileImageWidthMaximum = 0;
            ReplyFieldFileImageHeightMinimum = 0;
            ReplyFieldFileImageHeightMaximum = 0;
            ReplyFieldFileVideoWidthMinimum = 0;
            ReplyFieldFileVideoWidthMaximum = 0;
            ReplyFieldFileVideoHeightMaximum = 0;
            ReplyFieldFileVideoHeightMinimum = 0;
            ReplyFieldFileVideoDurationMinimum = 0;
            ReplyFieldFileVideoDurationMaximum = 0;
            ReplyFieldFileAudioDurationMinimum = 0;
            ReplyFieldFileAudioDurationMaximum = 0;
            ReplyFilePreviewWidthMaximum = 0;
            ReplyFilePreviewHeightMaximum = 0;
            ThreadFieldFileAvailability = false;
            ThreadFieldFileRequirement = false;
            ThreadFieldFileSizeMinimum = 0;
            ThreadFieldFileSizeMaximum = 0;
            ThreadFieldFileOriginality = false;
            ThreadFieldFileTypeCollection = "";
            ThreadFieldFileImageWidthMinimum = 0;
            ThreadFieldFileImageWidthMaximum = 0;
            ThreadFieldFileImageHeightMinimum = 0;
            ThreadFieldFileImageHeightMaximum = 0;
            ThreadFieldFileVideoWidthMinimum = 0;
            ThreadFieldFileVideoWidthMaximum = 0;
            ThreadFieldFileVideoHeightMaximum = 0;
            ThreadFieldFileVideoHeightMinimum = 0;
            ThreadFieldFileVideoDurationMinimum = 0;
            ThreadFieldFileVideoDurationMaximum = 0;
            ThreadFieldFileAudioDurationMinimum = 0;
            ThreadFieldFileAudioDurationMaximum = 0;
            ThreadFilePreviewWidthMaximum = 0;
            ThreadFilePreviewHeightMaximum = 0;

            ReplyFieldOptionSpoilerAvailability = false;
            ReplyFieldOptionSageAvailability = false;

            ThreadFieldOptionSpoilerAvailability = false;
            ThreadFieldOptionSageAvailability = false;
            ThreadFieldOptionUserIdAvailability = false;
            ThreadFieldOptionCountryAvailability = false;

            ReplyFieldPasswordAvailability = false;
            ReplyFieldPasswordRequirement = false;
            ReplyFieldPasswordLengthMinimum = 0;
            ReplyFieldPasswordLengthMaximum = 0;
            ThreadFieldPasswordAvailability = false;
            ThreadFieldPasswordRequirement = false;
            ThreadFieldPasswordLengthMinimum = 0;
            ThreadFieldPasswordLengthMaximum = 0;

            ReplyTimeMinimum = 0;
            ThreadTimeMinimum = 0;

            ReplyDeleteAvailability = false;
            ReplyDeleteTimeMinimum = 0;
            ReplyDeleteTimeMaximum = 0;
            ThreadDeleteAvailability = false;
            ThreadDeleteTimeMinimum = 0;
            ThreadDeleteTimeMaximum = 0;

            ReplyFileDeleteAvailability = false;
            ReplyFileDeleteTimeMinimum = 0;
            ReplyFileDeleteTimeMaximum = 0;
            ThreadFileDeleteAvailability = false;
            ThreadFileDeleteTimeMinimum = 0;
            ThreadFileDeleteTimeMaximum = 0;

            ReportBoardAvailability = false;
            ReportBoardLengthMinimum = 0;
            ReportBoardLengthMaximum = 0;
            ReportBoardIpMaximum = 0;
            ReportBoardTimeMinimum = 0;

            CountryIpVersion4BlockAvailability = false;
            CountryIpVersion4BlockCollection = "";
            CountryIpVersion4ExclusionIpNumberCollection = "";

            CountryIpVersion6BlockAvailability = false;
            CountryIpVersion6BlockCollection = "";
            CountryIpVersion6ExclusionIpNumberCollection = "";

            BadIpVersion4BlockAvailability = false;
            BadIpVersion4BlockExclusionIpNumberCollection = "";

            BadIpVersion6BlockAvailability = false;
            BadIpVersion6BlockExclusionIpNumberCollection = "";

            DnsBlockListIpVersion4Availability = false;
            DnsBlockListIpVersion4Cache = false;
            DnsBlockListIpVersion4Collection = "";
            DnsBlockListIpVersion4ExclusionIpNumberCollection = "";

            DnsBlockListIpVersion6Availability = false;
            DnsBlockListIpVersion6Cache = false;
            DnsBlockListIpVersion6Collection = "";
            DnsBlockListIpVersion6ExclusionIpNumberCollection = "";

            ApiBlockListIpVersion4Availability = false;
            ApiBlockListIpVersion4Cache = false;
            ApiBlockListIpVersion4Collection = "";
            ApiBlockListIpVersion4ExclusionIpNumberCollection = "";

            ApiBlockListIpVersion6Availability = false;
            ApiBlockListIpVersion6Cache = false;
            ApiBlockListIpVersion6Collection = "";
            ApiBlockListIpVersion6ExclusionIpNumberCollection = "";

            FieldVerificationType = VerificationType.None;

            VerificationPublicKey = "";
            VerificationSecretKey = "";

            ReplyFieldVerificationMode = VerificationMode.None;
            ReplyFieldVerificationLocalTime = 0;
            ThreadFieldVerificationMode = VerificationMode.None;
            ThreadFieldVerificationLocalTime = 0;

            SynchronizationThreadAvailability = false;
            SynchronizationBoardAvailability = false;

            SearchAvailability = false;
            CatalogAvailability = false;

            AnonymizationAvailability = false;
            AnonymizationTimeMaximum = 0;
        }
    }
}
