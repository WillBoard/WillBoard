using System;
using WillBoard.Core.Classes;
using WillBoard.Core.Enums;

namespace WillBoard.Core.Entities
{
    public class Board
    {
        public string BoardId { get; set; }
        public string Name { get; set; }

        public bool Availability { get; set; }

        public BoardType Type { get; set; }
        public string[] TypeGroupCollection { get; set; }

        public BoardAccessibility Accessibility { get; set; }
        public string AccessibilityPassword { get; set; }
        public UInt32[] AccessibilityIpVersion4NumberCollection { get; set; }
        public UInt128[] AccessibilityIpVersion6NumberCollection { get; set; }

        public BoardVisibility Visibility { get; set; }

        public string Anonymous { get; set; }
        public string Language { get; set; }
        public string TimeZone { get; set; }

        public bool OnlineCounterAvailability { get; set; }

        public CssTheme[] CssThemeCollection { get; set; }

        public string CssInline { get; set; }
        public string[] CssExternalCollection { get; set; }

        public string JsInline { get; set; }
        public string[] JsExternalCollection { get; set; }

        public string InformationAside { get; set; }
        public string InformationHeader { get; set; }
        public string InformationFooter { get; set; }

        public MarkupCustom[] MarkupStaticCustomCollection { get; set; }
        public MarkupCustom[] MarkupDynamicCustomCollection { get; set; }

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
        public string[] ReplyFieldFileTypeCollection { get; set; }
        public int ReplyFieldFileImageWidthMinimum { get; set; }
        public int ReplyFieldFileImageWidthMaximum { get; set; }
        public int ReplyFieldFileImageHeightMinimum { get; set; }
        public int ReplyFieldFileImageHeightMaximum { get; set; }
        public int ReplyFieldFileVideoWidthMinimum { get; set; }
        public int ReplyFieldFileVideoWidthMaximum { get; set; }
        public int ReplyFieldFileVideoHeightMinimum { get; set; }
        public int ReplyFieldFileVideoHeightMaximum { get; set; }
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
        public string[] ThreadFieldFileTypeCollection { get; set; }
        public int ThreadFieldFileImageWidthMinimum { get; set; }
        public int ThreadFieldFileImageWidthMaximum { get; set; }
        public int ThreadFieldFileImageHeightMinimum { get; set; }
        public int ThreadFieldFileImageHeightMaximum { get; set; }
        public int ThreadFieldFileVideoWidthMinimum { get; set; }
        public int ThreadFieldFileVideoWidthMaximum { get; set; }
        public int ThreadFieldFileVideoHeightMinimum { get; set; }
        public int ThreadFieldFileVideoHeightMaximum { get; set; }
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
        public string[] CountryIpVersion4BlockCollection { get; set; }
        public UInt32[] CountryIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool CountryIpVersion6BlockAvailability { get; set; }
        public string[] CountryIpVersion6BlockCollection { get; set; }
        public UInt128[] CountryIpVersion6ExclusionIpNumberCollection { get; set; }

        public bool BadIpVersion4BlockAvailability { get; set; }
        public UInt32[] BadIpVersion4BlockExclusionIpNumberCollection { get; set; }

        public bool BadIpVersion6BlockAvailability { get; set; }
        public UInt128[] BadIpVersion6BlockExclusionIpNumberCollection { get; set; }

        public bool DnsBlockListIpVersion4Availability { get; set; }
        public bool DnsBlockListIpVersion4Cache { get; set; }
        public BlockList[] DnsBlockListIpVersion4Collection { get; set; }
        public UInt32[] DnsBlockListIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool DnsBlockListIpVersion6Availability { get; set; }
        public bool DnsBlockListIpVersion6Cache { get; set; }
        public BlockList[] DnsBlockListIpVersion6Collection { get; set; }
        public UInt128[] DnsBlockListIpVersion6ExclusionIpNumberCollection { get; set; }

        public bool ApiBlockListIpVersion4Availability { get; set; }
        public bool ApiBlockListIpVersion4Cache { get; set; }
        public BlockList[] ApiBlockListIpVersion4Collection { get; set; }
        public UInt32[] ApiBlockListIpVersion4ExclusionIpNumberCollection { get; set; }

        public bool ApiBlockListIpVersion6Availability { get; set; }
        public bool ApiBlockListIpVersion6Cache { get; set; }
        public BlockList[] ApiBlockListIpVersion6Collection { get; set; }
        public UInt128[] ApiBlockListIpVersion6ExclusionIpNumberCollection { get; set; }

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

        public Board()
        {
        }

        public Board(string boardId)
        {
            BoardId = boardId;
            Name = "";

            Availability = false;

            Type = BoardType.Standard;
            TypeGroupCollection = Array.Empty<string>();

            Accessibility = BoardAccessibility.Public;
            AccessibilityPassword = "";
            AccessibilityIpVersion4NumberCollection = Array.Empty<UInt32>();
            AccessibilityIpVersion6NumberCollection = Array.Empty<UInt128>();

            Visibility = BoardVisibility.Hidden;

            Anonymous = "Anonymous";
            Language = "en";
            TimeZone = TimeZoneInfo.Utc.Id;

            OnlineCounterAvailability = false;

            CssThemeCollection = new CssTheme[]
            {
                new CssTheme()
                {
                    ThemeId = "main",
                    Name = "Main",
                    Path = ""
                },
                new CssTheme()
                {
                    ThemeId = "dark",
                    Name = "Dark",
                    Path = "/css/dark.css"
                },
            };

            CssInline = "";
            CssExternalCollection = Array.Empty<string>();

            JsInline = "";
            JsExternalCollection = Array.Empty<string>();

            InformationAside = "";
            InformationHeader = "";
            InformationFooter = "";

            MarkupStaticCustomCollection = Array.Empty<MarkupCustom>();
            MarkupDynamicCustomCollection = Array.Empty<MarkupCustom>();

            UserIdRequirement = false;
            CountryRequirement = false;

            PostAvailability = false;

            PageMaximum = 10;
            PageThreadMaximum = 10;

            ThreadReplyPreviewMaximum = 3;
            ThreadPinReplyPreviewMaximum = 1;

            ThreadBumpLockReplyMaximum = 2000;
            ThreadBumpLockTimeMaximum = 7776000;

            ThreadExcessiveTimeMaximum = 10800;

            ReplyFieldNameAvailability = false;
            ReplyFieldNameRequirement = false;
            ReplyFieldNameLengthMinimum = 0;
            ReplyFieldNameLengthMaximum = 32;
            ThreadFieldNameAvailability = false;
            ThreadFieldNameRequirement = false;
            ThreadFieldNameLengthMinimum = 0;
            ThreadFieldNameLengthMaximum = 32;

            ReplyFieldEmailAvailability = false;
            ReplyFieldEmailRequirement = false;
            ReplyFieldEmailLengthMinimum = 0;
            ReplyFieldEmailLengthMaximum = 32;
            ThreadFieldEmailAvailability = false;
            ThreadFieldEmailRequirement = false;
            ThreadFieldEmailLengthMinimum = 0;
            ThreadFieldEmailLengthMaximum = 32;

            ReplyFieldSubjectAvailability = false;
            ReplyFieldSubjectRequirement = false;
            ReplyFieldSubjectLengthMinimum = 0;
            ReplyFieldSubjectLengthMaximum = 32;
            ThreadFieldSubjectAvailability = false;
            ThreadFieldSubjectRequirement = false;
            ThreadFieldSubjectLengthMinimum = 0;
            ThreadFieldSubjectLengthMaximum = 32;

            ReplyFieldMessageAvailability = true;
            ReplyFieldMessageRequirement = true;
            ReplyFieldMessageLengthMinimum = 0;
            ReplyFieldMessageLengthMaximum = 5000;
            ReplyFieldMessageLineMaximum = 50;
            ReplyFieldMessageLinkMaximum = 10;
            ReplyFieldMessageMentionMaximum = 10;
            ThreadFieldMessageAvailability = true;
            ThreadFieldMessageRequirement = true;
            ThreadFieldMessageLengthMinimum = 0;
            ThreadFieldMessageLengthMaximum = 5000;
            ThreadFieldMessageLineMaximum = 50;
            ThreadFieldMessageLinkMaximum = 10;
            ThreadFieldMessageMentionMaximum = 10;

            ReplyFieldFileAvailability = true;
            ReplyFieldFileRequirement = false;
            ReplyFieldFileSizeMinimum = 1;
            ReplyFieldFileSizeMaximum = 10485760;
            ReplyFieldFileOriginality = true;
            ReplyFieldFileTypeCollection = Array.Empty<string>();
            ReplyFieldFileImageWidthMinimum = 1;
            ReplyFieldFileImageWidthMaximum = 10000;
            ReplyFieldFileImageHeightMinimum = 1;
            ReplyFieldFileImageHeightMaximum = 10000;
            ReplyFieldFileVideoWidthMinimum = 1;
            ReplyFieldFileVideoWidthMaximum = 10000;
            ReplyFieldFileVideoHeightMinimum = 1;
            ReplyFieldFileVideoHeightMaximum = 10000;
            ReplyFieldFileVideoDurationMinimum = 1;
            ReplyFieldFileVideoDurationMaximum = 3600;
            ReplyFieldFileAudioDurationMinimum = 1;
            ReplyFieldFileAudioDurationMaximum = 3600;
            ReplyFilePreviewWidthMaximum = 128;
            ReplyFilePreviewHeightMaximum = 128;
            ThreadFieldFileAvailability = true;
            ThreadFieldFileRequirement = true;
            ThreadFieldFileSizeMinimum = 1;
            ThreadFieldFileSizeMaximum = 10485760;
            ThreadFieldFileOriginality = true;
            ThreadFieldFileTypeCollection = Array.Empty<string>();
            ThreadFieldFileImageWidthMinimum = 1;
            ThreadFieldFileImageWidthMaximum = 10000;
            ThreadFieldFileImageHeightMinimum = 1;
            ThreadFieldFileImageHeightMaximum = 10000;
            ThreadFieldFileVideoWidthMinimum = 1;
            ThreadFieldFileVideoWidthMaximum = 10000;
            ThreadFieldFileVideoHeightMinimum = 1;
            ThreadFieldFileVideoHeightMaximum = 10000;
            ThreadFieldFileVideoDurationMinimum = 1;
            ThreadFieldFileVideoDurationMaximum = 3600;
            ThreadFieldFileAudioDurationMinimum = 1;
            ThreadFieldFileAudioDurationMaximum = 3600;
            ThreadFilePreviewWidthMaximum = 256;
            ThreadFilePreviewHeightMaximum = 256;

            ReplyFieldOptionSpoilerAvailability = false;
            ReplyFieldOptionSageAvailability = false;

            ThreadFieldOptionSpoilerAvailability = false;
            ThreadFieldOptionSageAvailability = false;
            ThreadFieldOptionUserIdAvailability = false;
            ThreadFieldOptionCountryAvailability = false;

            ReplyTimeMinimum = 15;
            ThreadTimeMinimum = 600;

            ReplyFieldPasswordAvailability = true;
            ReplyFieldPasswordRequirement = true;
            ReplyFieldPasswordLengthMinimum = 6;
            ReplyFieldPasswordLengthMaximum = 64;
            ThreadFieldPasswordAvailability = true;
            ThreadFieldPasswordRequirement = true;
            ThreadFieldPasswordLengthMinimum = 6;
            ThreadFieldPasswordLengthMaximum = 64;

            ReplyDeleteAvailability = true;
            ReplyDeleteTimeMinimum = 1;
            ReplyDeleteTimeMaximum = 1440;
            ThreadDeleteAvailability = true;
            ThreadDeleteTimeMinimum = 1;
            ThreadDeleteTimeMaximum = 1440;

            ReplyFileDeleteAvailability = true;
            ReplyFileDeleteTimeMinimum = 1;
            ReplyFileDeleteTimeMaximum = 1440;
            ThreadFileDeleteAvailability = true;
            ThreadFileDeleteTimeMinimum = 1;
            ThreadFileDeleteTimeMaximum = 1440;

            ReportBoardAvailability = true;
            ReportBoardLengthMinimum = 6;
            ReportBoardLengthMaximum = 64;
            ReportBoardIpMaximum = 20;
            ReportBoardTimeMinimum = 15;

            CountryIpVersion4BlockAvailability = false;
            CountryIpVersion4BlockCollection = Array.Empty<string>();
            CountryIpVersion4ExclusionIpNumberCollection = Array.Empty<UInt32>();

            CountryIpVersion6BlockAvailability = false;
            CountryIpVersion6BlockCollection = Array.Empty<string>();
            CountryIpVersion6ExclusionIpNumberCollection = Array.Empty<UInt128>();

            BadIpVersion4BlockAvailability = false;
            BadIpVersion4BlockExclusionIpNumberCollection = Array.Empty<UInt32>();

            BadIpVersion6BlockAvailability = false;
            BadIpVersion6BlockExclusionIpNumberCollection = Array.Empty<UInt128>();

            DnsBlockListIpVersion4Availability = false;
            DnsBlockListIpVersion4Collection = Array.Empty<BlockList>();
            DnsBlockListIpVersion4ExclusionIpNumberCollection = Array.Empty<UInt32>();

            DnsBlockListIpVersion6Availability = false;
            DnsBlockListIpVersion6Collection = Array.Empty<BlockList>();
            DnsBlockListIpVersion6ExclusionIpNumberCollection = Array.Empty<UInt128>();

            ApiBlockListIpVersion4Availability = false;
            ApiBlockListIpVersion4Collection = Array.Empty<BlockList>();
            ApiBlockListIpVersion4ExclusionIpNumberCollection = Array.Empty<UInt32>();

            ApiBlockListIpVersion6Availability = false;
            ApiBlockListIpVersion6Collection = Array.Empty<BlockList>();
            ApiBlockListIpVersion6ExclusionIpNumberCollection = Array.Empty<UInt128>();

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
