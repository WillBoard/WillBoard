namespace WillBoard.Core.Consts
{
    public static class TranslationKey
    {
        // Generic
        public const string Error = nameof(Error);
        public const string ErrorNotFound = nameof(ErrorNotFound);
        public const string ErrorForbidden = nameof(ErrorForbidden);
        public const string ErrorUnauthorized = nameof(ErrorUnauthorized);
        public const string ErrorBadRequest = nameof(ErrorBadRequest);
        public const string ErrorCsrf = nameof(ErrorCsrf);
        public const string ErrorPassword = nameof(ErrorPassword);
        public const string ErrorSignIn = nameof(ErrorSignIn);

        // Post
        public const string ErrorPostAvailability = nameof(ErrorPostAvailability);

        public const string ErrorReplyNotFoundThread = nameof(ErrorReplyNotFoundThread);
        public const string ErrorReplyThreadReplyLock = nameof(ErrorReplyThreadReplyLock);
        public const string ErrorReplyThreadExcessive = nameof(ErrorReplyThreadExcessive);

        public const string ErrorCountryIpVersion4Block = nameof(ErrorCountryIpVersion4Block);
        public const string ErrorBadIpVersion4Block = nameof(ErrorBadIpVersion4Block);
        public const string ErrorDnsBlockListIpVersion4 = nameof(ErrorDnsBlockListIpVersion4);
        public const string ErrorApiBlockListIpVersion4 = nameof(ErrorApiBlockListIpVersion4);

        public const string ErrorCountryIpVersion6Block = nameof(ErrorCountryIpVersion6Block);
        public const string ErrorBadIpVersion6Block = nameof(ErrorBadIpVersion6Block);
        public const string ErrorDnsBlockListIpVersion6 = nameof(ErrorDnsBlockListIpVersion6);
        public const string ErrorApiBlockListIpVersion6 = nameof(ErrorApiBlockListIpVersion6);

        public const string ErrorBan = nameof(ErrorBan);
        public const string ErrorVerification = nameof(ErrorVerification);

        public const string ErrorCreatePost = nameof(ErrorCreatePost);

        // Thread
        public const string ErrorThreadTimeMin = nameof(ErrorThreadTimeMin);

        public const string ErrorThreadFieldNameAvailability = nameof(ErrorThreadFieldNameAvailability);
        public const string ErrorThreadFieldNameRequirement = nameof(ErrorThreadFieldNameRequirement);
        public const string ErrorThreadFieldNameLengthMin = nameof(ErrorThreadFieldNameLengthMin);
        public const string ErrorThreadFieldNameLengthMax = nameof(ErrorThreadFieldNameLengthMax);

        public const string ErrorThreadFieldEmailAvailability = nameof(ErrorThreadFieldEmailAvailability);
        public const string ErrorThreadFieldEmailRequirement = nameof(ErrorThreadFieldEmailRequirement);
        public const string ErrorThreadFieldEmailLengthMin = nameof(ErrorThreadFieldEmailLengthMin);
        public const string ErrorThreadFieldEmailLengthMax = nameof(ErrorThreadFieldEmailLengthMax);

        public const string ErrorThreadFieldSubjectAvailability = nameof(ErrorThreadFieldSubjectAvailability);
        public const string ErrorThreadFieldSubjectRequirement = nameof(ErrorThreadFieldSubjectRequirement);
        public const string ErrorThreadFieldSubjectLengthMin = nameof(ErrorThreadFieldSubjectLengthMin);
        public const string ErrorThreadFieldSubjectLengthMax = nameof(ErrorThreadFieldSubjectLengthMax);

        public const string ErrorThreadFieldPasswordAvailability = nameof(ErrorThreadFieldPasswordAvailability);
        public const string ErrorThreadFieldPasswordRequirement = nameof(ErrorThreadFieldPasswordRequirement);
        public const string ErrorThreadFieldPasswordLengthMin = nameof(ErrorThreadFieldPasswordLengthMin);
        public const string ErrorThreadFieldPasswordLengthMax = nameof(ErrorThreadFieldPasswordLengthMax);

        public const string ErrorThreadFieldMessageAvailability = nameof(ErrorThreadFieldMessageAvailability);
        public const string ErrorThreadFieldMessageRequirement = nameof(ErrorThreadFieldMessageRequirement);
        public const string ErrorThreadFieldMessageLengthMin = nameof(ErrorThreadFieldMessageLengthMin);
        public const string ErrorThreadFieldMessageLengthMax = nameof(ErrorThreadFieldMessageLengthMax);
        public const string ErrorThreadFieldMessageLinesMax = nameof(ErrorThreadFieldMessageLinesMax);
        public const string ErrorThreadFieldMessageLinkMax = nameof(ErrorThreadFieldMessageLinkMax);
        public const string ErrorThreadFieldMessageMentionMax = nameof(ErrorThreadFieldMessageMentionMax);

        public const string ErrorThreadFieldFileAvailability = nameof(ErrorThreadFieldFileAvailability);
        public const string ErrorThreadFieldFileRequirement = nameof(ErrorThreadFieldFileRequirement);
        public const string ErrorThreadFieldFileOriginality = nameof(ErrorThreadFieldFileOriginality);
        public const string ErrorThreadFieldFileSizeMin = nameof(ErrorThreadFieldFileSizeMin);
        public const string ErrorThreadFieldFileSizeMax = nameof(ErrorThreadFieldFileSizeMax);
        public const string ErrorThreadFieldFileNameLengthMin = nameof(ErrorThreadFieldFileNameLengthMin);
        public const string ErrorThreadFieldFileNameLengthMax = nameof(ErrorThreadFieldFileNameLengthMax);
        public const string ErrorThreadFieldFileType = nameof(ErrorThreadFieldFileType);

        public const string ErrorThreadFieldFile = nameof(ErrorThreadFieldFile);
        public const string ErrorThreadFieldFileImageWidthMin = nameof(ErrorThreadFieldFileImageWidthMin);
        public const string ErrorThreadFieldFileImageWidthMax = nameof(ErrorThreadFieldFileImageWidthMax);
        public const string ErrorThreadFieldFileImageHeightMin = nameof(ErrorThreadFieldFileImageHeightMin);
        public const string ErrorThreadFieldFileImageHeightMax = nameof(ErrorThreadFieldFileImageHeightMax);
        public const string ErrorThreadFieldFileVideoDurationMin = nameof(ErrorThreadFieldFileVideoDurationMin);
        public const string ErrorThreadFieldFileVideoDurationMax = nameof(ErrorThreadFieldFileVideoDurationMax);
        public const string ErrorThreadFieldFileVideoWidthMin = nameof(ErrorThreadFieldFileVideoWidthMin);
        public const string ErrorThreadFieldFileVideoWidthMax = nameof(ErrorThreadFieldFileVideoWidthMax);
        public const string ErrorThreadFieldFileVideoHeightMin = nameof(ErrorThreadFieldFileVideoHeightMin);
        public const string ErrorThreadFieldFileVideoHeightMax = nameof(ErrorThreadFieldFileVideoHeightMax);
        public const string ErrorThreadFieldFileAudioDurationMin = nameof(ErrorThreadFieldFileAudioDurationMin);
        public const string ErrorThreadFieldFileAudioDurationMax = nameof(ErrorThreadFieldFileAudioDurationMax);

        // Reply
        public const string ErrorReplyTimeMin = nameof(ErrorReplyTimeMin);

        public const string ErrorReplyFieldNameAvailability = nameof(ErrorReplyFieldNameAvailability);
        public const string ErrorReplyFieldNameRequirement = nameof(ErrorReplyFieldNameRequirement);
        public const string ErrorReplyFieldNameLengthMin = nameof(ErrorReplyFieldNameLengthMin);
        public const string ErrorReplyFieldNameLengthMax = nameof(ErrorReplyFieldNameLengthMax);

        public const string ErrorReplyFieldEmailAvailability = nameof(ErrorReplyFieldEmailAvailability);
        public const string ErrorReplyFieldEmailRequirement = nameof(ErrorReplyFieldEmailRequirement);
        public const string ErrorReplyFieldEmailLengthMin = nameof(ErrorReplyFieldEmailLengthMin);
        public const string ErrorReplyFieldEmailLengthMax = nameof(ErrorReplyFieldEmailLengthMax);

        public const string ErrorReplyFieldSubjectAvailability = nameof(ErrorReplyFieldSubjectAvailability);
        public const string ErrorReplyFieldSubjectRequirement = nameof(ErrorReplyFieldSubjectRequirement);
        public const string ErrorReplyFieldSubjectLengthMin = nameof(ErrorReplyFieldSubjectLengthMin);
        public const string ErrorReplyFieldSubjectLengthMax = nameof(ErrorReplyFieldSubjectLengthMax);

        public const string ErrorReplyFieldPasswordAvailability = nameof(ErrorReplyFieldPasswordAvailability);
        public const string ErrorReplyFieldPasswordRequirement = nameof(ErrorReplyFieldPasswordRequirement);
        public const string ErrorReplyFieldPasswordLengthMin = nameof(ErrorReplyFieldPasswordLengthMin);
        public const string ErrorReplyFieldPasswordLengthMax = nameof(ErrorReplyFieldPasswordLengthMax);

        public const string ErrorReplyFieldMessageAvailability = nameof(ErrorReplyFieldMessageAvailability);
        public const string ErrorReplyFieldMessageRequirement = nameof(ErrorReplyFieldMessageRequirement);
        public const string ErrorReplyFieldMessageLengthMin = nameof(ErrorReplyFieldMessageLengthMin);
        public const string ErrorReplyFieldMessageLengthMax = nameof(ErrorReplyFieldMessageLengthMax);
        public const string ErrorReplyFieldMessageLinesMax = nameof(ErrorReplyFieldMessageLinesMax);
        public const string ErrorReplyFieldMessageLinkMax = nameof(ErrorReplyFieldMessageLinkMax);
        public const string ErrorReplyFieldMessageMentionMax = nameof(ErrorReplyFieldMessageMentionMax);

        public const string ErrorReplyFieldFileAvailability = nameof(ErrorReplyFieldFileAvailability);
        public const string ErrorReplyFieldFileRequirement = nameof(ErrorReplyFieldFileRequirement);
        public const string ErrorReplyFieldFileOriginality = nameof(ErrorReplyFieldFileOriginality);
        public const string ErrorReplyFieldFileSizeMin = nameof(ErrorReplyFieldFileSizeMin);
        public const string ErrorReplyFieldFileSizeMax = nameof(ErrorReplyFieldFileSizeMax);
        public const string ErrorReplyFieldFileNameLengthMin = nameof(ErrorReplyFieldFileNameLengthMin);
        public const string ErrorReplyFieldFileNameLengthMax = nameof(ErrorReplyFieldFileNameLengthMax);
        public const string ErrorReplyFieldFileType = nameof(ErrorReplyFieldFileType);

        public const string ErrorReplyFieldFile = nameof(ErrorReplyFieldFile);
        public const string ErrorReplyFieldFileImageWidthMin = nameof(ErrorReplyFieldFileImageWidthMin);
        public const string ErrorReplyFieldFileImageWidthMax = nameof(ErrorReplyFieldFileImageWidthMax);
        public const string ErrorReplyFieldFileImageHeightMin = nameof(ErrorReplyFieldFileImageHeightMin);
        public const string ErrorReplyFieldFileImageHeightMax = nameof(ErrorReplyFieldFileImageHeightMax);
        public const string ErrorReplyFieldFileVideoDurationMin = nameof(ErrorReplyFieldFileVideoDurationMin);
        public const string ErrorReplyFieldFileVideoDurationMax = nameof(ErrorReplyFieldFileVideoDurationMax);
        public const string ErrorReplyFieldFileVideoWidthMin = nameof(ErrorReplyFieldFileVideoWidthMin);
        public const string ErrorReplyFieldFileVideoWidthMax = nameof(ErrorReplyFieldFileVideoWidthMax);
        public const string ErrorReplyFieldFileVideoHeightMin = nameof(ErrorReplyFieldFileVideoHeightMin);
        public const string ErrorReplyFieldFileVideoHeightMax = nameof(ErrorReplyFieldFileVideoHeightMax);
        public const string ErrorReplyFieldFileAudioDurationMin = nameof(ErrorReplyFieldFileAudioDurationMin);
        public const string ErrorReplyFieldFileAudioDurationMax = nameof(ErrorReplyFieldFileAudioDurationMax);

        // Delete
        public const string ErrorNotFoundDeleteFile = nameof(ErrorNotFoundDeleteFile);

        public const string ErrorThreadDeleteAvailability = nameof(ErrorThreadDeleteAvailability);
        public const string ErrorThreadDeleteTimeMin = nameof(ErrorThreadDeleteTimeMin);
        public const string ErrorThreadDeleteTimeMax = nameof(ErrorThreadDeleteTimeMax);

        public const string ErrorThreadFileDeleteAvailability = nameof(ErrorThreadFileDeleteAvailability);
        public const string ErrorThreadFileDeleteTimeMin = nameof(ErrorThreadFileDeleteTimeMin);
        public const string ErrorThreadFileDeleteTimeMax = nameof(ErrorThreadFileDeleteTimeMax);

        public const string ErrorReplyDeleteAvailability = nameof(ErrorReplyDeleteAvailability);
        public const string ErrorReplyDeleteTimeMin = nameof(ErrorReplyDeleteTimeMin);
        public const string ErrorReplyDeleteTimeMax = nameof(ErrorReplyDeleteTimeMax);

        public const string ErrorReplyFileDeleteAvailability = nameof(ErrorReplyFileDeleteAvailability);
        public const string ErrorReplyFileDeleteTimeMin = nameof(ErrorReplyFileDeleteTimeMin);
        public const string ErrorReplyFileDeleteTimeMax = nameof(ErrorReplyFileDeleteTimeMax);

        // Report
        public const string ErrorReportBoardAvailability = nameof(ErrorReportBoardAvailability);
        public const string ErrorReportBoardReasonLengthMin = nameof(ErrorReportBoardReasonLengthMin);
        public const string ErrorReportBoardReasonLengthMax = nameof(ErrorReportBoardReasonLengthMax);
        public const string ErrorReportBoardIpMax = nameof(ErrorReportBoardIpMax);
        public const string ErrorReportBoardTimeMin = nameof(ErrorReportBoardTimeMin);

        public const string ErrorReportSystemAvailability = nameof(ErrorReportSystemAvailability);
        public const string ErrorReportSystemReasonLengthMin = nameof(ErrorReportSystemReasonLengthMin);
        public const string ErrorReportSystemReasonLengthMax = nameof(ErrorReportSystemReasonLengthMax);
        public const string ErrorReportSystemIpMax = nameof(ErrorReportSystemIpMax);
        public const string ErrorReportSystemTimeMin = nameof(ErrorReportSystemTimeMin);

        // Ban
        public const string Ban = nameof(Ban);
        public const string YourIpAddressIsNotBanned = nameof(YourIpAddressIsNotBanned);
        public const string YourIpAddressIsBannedOnForTheFollowingReason = nameof(YourIpAddressIsBannedOnForTheFollowingReason);
        public const string YourIpAddressIsBannedOnAllBoardsForTheFollowingReason = nameof(YourIpAddressIsBannedOnAllBoardsForTheFollowingReason);
        public const string BanWasCreatedOnUtcAndWillExpireOnUtc = nameof(BanWasCreatedOnUtcAndWillExpireOnUtc);
        public const string BanWasCreatedOnUtcAndWillNeverExpire = nameof(BanWasCreatedOnUtcAndWillNeverExpire);
        public const string YouCanAppealForTheBanEnterJustificationBelow = nameof(YouCanAppealForTheBanEnterJustificationBelow);
        public const string YouAlreadyAppealedAppeal = nameof(YouAlreadyAppealedAppeal);
        public const string YouCanNotAppealForThisBan = nameof(YouCanNotAppealForThisBan);

        // Ban Appeal
        public const string ErrorBanAppealAvailability = nameof(ErrorBanAppealAvailability);
        public const string ErrorBanAppealMessageLengthMin = nameof(ErrorBanAppealMessageLengthMin);
        public const string ErrorBanAppealMessageLengthMax = nameof(ErrorBanAppealMessageLengthMax);

        // Labels
        public const string Delete = nameof(Delete);
        public const string Post = nameof(Post);
        public const string File = nameof(File);
        public const string ReplyOmitted = nameof(ReplyOmitted);
        public const string ReplyExpanded = nameof(ReplyExpanded);
        public const string RepliesOmitted = nameof(RepliesOmitted);
        public const string RepliesExpanded = nameof(RepliesExpanded);
        public const string Hide = nameof(Hide);
        public const string Show = nameof(Show);
        public const string NewThread = nameof(NewThread);
        public const string Reply = nameof(Reply);
        public const string Thread = nameof(Thread);
        public const string ReplyIn = nameof(ReplyIn);
        public const string Curb = nameof(Curb);
        public const string Uncurb = nameof(Uncurb);
        public const string Watch = nameof(Watch);
        public const string Unwatch = nameof(Unwatch);
        public const string Options = nameof(Options);
        public const string FileDeleted = nameof(FileDeleted);
        public const string Report = nameof(Report);
        public const string Yes = nameof(Yes);
        public const string No = nameof(No);
        public const string Name = nameof(Name);
        public const string Subject = nameof(Subject);
        public const string Email = nameof(Email);
        public const string Message = nameof(Message);
        public const string Captcha = nameof(Captcha);
        public const string Password = nameof(Password);
        public const string HidePreview = nameof(HidePreview);
        public const string UnhidePreview = nameof(UnhidePreview);
        public const string LongContentOmitted = nameof(LongContentOmitted);
        public const string LongContentExpanded = nameof(LongContentExpanded);
        public const string Sage = nameof(Sage);
        public const string Spoiler = nameof(Spoiler);
        public const string Country = nameof(Country);
        public const string UserId = nameof(UserId);
        public const string Submit = nameof(Submit);
        public const string Search = nameof(Search);
        public const string PostId = nameof(PostId);
        public const string ThreadId = nameof(ThreadId);
        public const string Type = nameof(Type);
        public const string Order = nameof(Order);
        public const string All = nameof(All);
        public const string With = nameof(With);
        public const string Without = nameof(Without);
        public const string Oldest = nameof(Oldest);
        public const string Latest = nameof(Latest);

        // Administration
        public const string ErrorInvalidIpVersion = nameof(ErrorInvalidIpVersion);
        public const string ErrorInvalidIpNumber = nameof(ErrorInvalidIpNumber);
        public const string ErrorInvalidIpNumberFrom = nameof(ErrorInvalidIpNumberFrom);
        public const string ErrorInvalidIpNumberTo = nameof(ErrorInvalidIpNumberTo);
        public const string ErrorInvalidBoardId = nameof(ErrorInvalidBoardId);
        public const string ErrorUnavailableBoardId = nameof(ErrorUnavailableBoardId);

        public const string ErrorInvitationFieldMessageRequirement = nameof(ErrorInvitationFieldMessageRequirement);
        public const string ErrorInvitationFieldMessageLengthMin = nameof(ErrorInvitationFieldMessageLengthMin);
        public const string ErrorInvitationFieldMessageLengthMax = nameof(ErrorInvitationFieldMessageLengthMax);
        public const string ErrorInvitationBoardMax = nameof(ErrorInvitationBoardMax);

        public const string ErrorNewPassword = nameof(ErrorNewPassword);
        public const string ErrorNewPasswordConfirmation = nameof(ErrorNewPasswordConfirmation);
        public const string ErrorCurrentPassword = nameof(ErrorCurrentPassword);
    }
}
