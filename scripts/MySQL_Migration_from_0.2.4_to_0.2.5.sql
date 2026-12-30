ALTER TABLE `Board`
    RENAME COLUMN `PageMax` TO `PageMaximum`,
    RENAME COLUMN `PageThreadMax` TO `PageThreadMaximum`,
    RENAME COLUMN `ThreadReplyPreviewMax` TO `ThreadReplyPreviewMaximum`,
    RENAME COLUMN `ThreadPinReplyPreviewMax` TO `ThreadPinReplyPreviewMaximum`,
    RENAME COLUMN `ThreadBumpLockReplyMax` TO `ThreadBumpLockReplyMaximum`,
    RENAME COLUMN `ThreadBumpLockTimeMax` TO `ThreadBumpLockTimeMaximum`,
    RENAME COLUMN `ThreadExcessiveTimeMax` TO `ThreadExcessiveTimeMaximum`,
    RENAME COLUMN `ReplyFieldNameLengthMin` TO `ReplyFieldNameLengthMinimum`,
    RENAME COLUMN `ReplyFieldNameLengthMax` TO `ReplyFieldNameLengthMaximum`,
    RENAME COLUMN `ThreadFieldNameLengthMin` TO `ThreadFieldNameLengthMinimum`,
    RENAME COLUMN `ThreadFieldNameLengthMax` TO `ThreadFieldNameLengthMaximum`,
    RENAME COLUMN `ReplyFieldEmailLengthMin` TO `ReplyFieldEmailLengthMinimum`,
    RENAME COLUMN `ReplyFieldEmailLengthMax` TO `ReplyFieldEmailLengthMaximum`,
    RENAME COLUMN `ThreadFieldEmailLengthMin` TO `ThreadFieldEmailLengthMinimum`,
    RENAME COLUMN `ThreadFieldEmailLengthMax` TO `ThreadFieldEmailLengthMaximum`,
    RENAME COLUMN `ReplyFieldSubjectLengthMin` TO `ReplyFieldSubjectLengthMinimum`,
    RENAME COLUMN `ReplyFieldSubjectLengthMax` TO `ReplyFieldSubjectLengthMaximum`,
    RENAME COLUMN `ThreadFieldSubjectLengthMin` TO `ThreadFieldSubjectLengthMinimum`,
    RENAME COLUMN `ThreadFieldSubjectLengthMax` TO `ThreadFieldSubjectLengthMaximum`,
    RENAME COLUMN `ReplyFieldMessageLengthMin` TO `ReplyFieldMessageLengthMinimum`,
    RENAME COLUMN `ReplyFieldMessageLengthMax` TO `ReplyFieldMessageLengthMaximum`,
    RENAME COLUMN `ReplyFieldMessageLineMax` TO `ReplyFieldMessageLineMaximum`,
    RENAME COLUMN `ReplyFieldMessageLinkMax` TO `ReplyFieldMessageLinkMaximum`,
    RENAME COLUMN `ReplyFieldMessageMentionMax` TO `ReplyFieldMessageMentionMaximum`,
    RENAME COLUMN `ThreadFieldMessageLengthMin` TO `ThreadFieldMessageLengthMinimum`,
    RENAME COLUMN `ThreadFieldMessageLengthMax` TO `ThreadFieldMessageLengthMaximum`,
    RENAME COLUMN `ThreadFieldMessageLineMax` TO `ThreadFieldMessageLineMaximum`,
    RENAME COLUMN `ThreadFieldMessageLinkMax` TO `ThreadFieldMessageLinkMaximum`,
    RENAME COLUMN `ThreadFieldMessageMentionMax` TO `ThreadFieldMessageMentionMaximum`,
    RENAME COLUMN `ReplyFieldFileSizeMin` TO `ReplyFieldFileSizeMinimum`,
    RENAME COLUMN `ReplyFieldFileSizeMax` TO `ReplyFieldFileSizeMaximum`,
    RENAME COLUMN `ReplyFieldFileImageWidthMin` TO `ReplyFieldFileImageWidthMinimum`,
    RENAME COLUMN `ReplyFieldFileImageWidthMax` TO `ReplyFieldFileImageWidthMaximum`,
    RENAME COLUMN `ReplyFieldFileImageHeightMin` TO `ReplyFieldFileImageHeightMinimum`,
    RENAME COLUMN `ReplyFieldFileImageHeightMax` TO `ReplyFieldFileImageHeightMaximum`,
    RENAME COLUMN `ReplyFieldFileVideoWidthMin` TO `ReplyFieldFileVideoWidthMinimum`,
    RENAME COLUMN `ReplyFieldFileVideoWidthMax` TO `ReplyFieldFileVideoWidthMaximum`,
    RENAME COLUMN `ReplyFieldFileVideoHeightMin` TO `ReplyFieldFileVideoHeightMinimum`,
    RENAME COLUMN `ReplyFieldFileVideoHeightMax` TO `ReplyFieldFileVideoHeightMaximum`,
    RENAME COLUMN `ReplyFieldFileVideoDurationMin` TO `ReplyFieldFileVideoDurationMinimum`,
    RENAME COLUMN `ReplyFieldFileVideoDurationMax` TO `ReplyFieldFileVideoDurationMaximum`,
    RENAME COLUMN `ReplyFieldFileAudioDurationMin` TO `ReplyFieldFileAudioDurationMinimum`,
    RENAME COLUMN `ReplyFieldFileAudioDurationMax` TO `ReplyFieldFileAudioDurationMaximum`,
    RENAME COLUMN `ReplyFilePreviewWidthMax` TO `ReplyFilePreviewWidthMaximum`,
    RENAME COLUMN `ReplyFilePreviewHeightMax` TO `ReplyFilePreviewHeightMaximum`,
    RENAME COLUMN `ThreadFieldFileSizeMin` TO `ThreadFieldFileSizeMinimum`,
    RENAME COLUMN `ThreadFieldFileSizeMax` TO `ThreadFieldFileSizeMaximum`,
    RENAME COLUMN `ThreadFieldFileImageWidthMin` TO `ThreadFieldFileImageWidthMinimum`,
    RENAME COLUMN `ThreadFieldFileImageWidthMax` TO `ThreadFieldFileImageWidthMaximum`,
    RENAME COLUMN `ThreadFieldFileImageHeightMin` TO `ThreadFieldFileImageHeightMinimum`,
    RENAME COLUMN `ThreadFieldFileImageHeightMax` TO `ThreadFieldFileImageHeightMaximum`,
    RENAME COLUMN `ThreadFieldFileVideoWidthMin` TO `ThreadFieldFileVideoWidthMinimum`,
    RENAME COLUMN `ThreadFieldFileVideoWidthMax` TO `ThreadFieldFileVideoWidthMaximum`,
    RENAME COLUMN `ThreadFieldFileVideoHeightMin` TO `ThreadFieldFileVideoHeightMinimum`,
    RENAME COLUMN `ThreadFieldFileVideoHeightMax` TO `ThreadFieldFileVideoHeightMaximum`,
    RENAME COLUMN `ThreadFieldFileVideoDurationMin` TO `ThreadFieldFileVideoDurationMinimum`,
    RENAME COLUMN `ThreadFieldFileVideoDurationMax` TO `ThreadFieldFileVideoDurationMaximum`,
    RENAME COLUMN `ThreadFieldFileAudioDurationMin` TO `ThreadFieldFileAudioDurationMinimum`,
    RENAME COLUMN `ThreadFieldFileAudioDurationMax` TO `ThreadFieldFileAudioDurationMaximum`,
    RENAME COLUMN `ThreadFilePreviewWidthMax` TO `ThreadFilePreviewWidthMaximum`,
    RENAME COLUMN `ThreadFilePreviewHeightMax` TO `ThreadFilePreviewHeightMaximum`,
    RENAME COLUMN `ReplyFieldPasswordLengthMin` TO `ReplyFieldPasswordLengthMinimum`,
    RENAME COLUMN `ReplyFieldPasswordLengthMax` TO `ReplyFieldPasswordLengthMaximum`,
    RENAME COLUMN `ThreadFieldPasswordLengthMin` TO `ThreadFieldPasswordLengthMinimum`,
    RENAME COLUMN `ThreadFieldPasswordLengthMax` TO `ThreadFieldPasswordLengthMaximum`,
    RENAME COLUMN `ReplyTimeMin` TO `ReplyTimeMinimum`,
    RENAME COLUMN `ThreadTimeMin` TO `ThreadTimeMinimum`,
    RENAME COLUMN `ReplyDeleteTimeMin` TO `ReplyDeleteTimeMinimum`,
    RENAME COLUMN `ReplyDeleteTimeMax` TO `ReplyDeleteTimeMaximum`,
    RENAME COLUMN `ThreadDeleteTimeMin` TO `ThreadDeleteTimeMinimum`,
    RENAME COLUMN `ThreadDeleteTimeMax` TO `ThreadDeleteTimeMaximum`,
    RENAME COLUMN `ReplyFileDeleteTimeMin` TO `ReplyFileDeleteTimeMinimum`,
    RENAME COLUMN `ReplyFileDeleteTimeMax` TO `ReplyFileDeleteTimeMaximum`,
    RENAME COLUMN `ThreadFileDeleteTimeMin` TO `ThreadFileDeleteTimeMinimum`,
    RENAME COLUMN `ThreadFileDeleteTimeMax` TO `ThreadFileDeleteTimeMaximum`,
    RENAME COLUMN `ReportBoardLengthMin` TO `ReportBoardLengthMinimum`,
    RENAME COLUMN `ReportBoardLengthMax` TO `ReportBoardLengthMaximum`,
    RENAME COLUMN `ReportBoardIpMax` TO `ReportBoardIpMaximum`,
    RENAME COLUMN `ReportBoardTimeMin` TO `ReportBoardTimeMinimum`,
    RENAME COLUMN `AnonymizationTimeMax` TO `AnonymizationTimeMaximum`;

UPDATE `Configuration` SET `Key` = 'ReportSystemLengthMinimum' WHERE `Key` = 'ReportSystemLengthMin';
UPDATE `Configuration` SET `Key` = 'ReportSystemLengthMaximum' WHERE `Key` = 'ReportSystemLengthMax';
UPDATE `Configuration` SET `Key` = 'ReportSystemIpMaximum' WHERE `Key` = 'ReportSystemIpMax';
UPDATE `Configuration` SET `Key` = 'ReportSystemTimeMinimum' WHERE `Key` = 'ReportSystemTimeMin';
UPDATE `Configuration` SET `Key` = 'InvitationLengthMinimum' WHERE `Key` = 'InvitationLengthMin';
UPDATE `Configuration` SET `Key` = 'InvitationLengthMaximum' WHERE `Key` = 'InvitationLengthMax';
UPDATE `Configuration` SET `Key` = 'InvitationBoardMaximum' WHERE `Key` = 'InvitationBoardMax';

UPDATE `Translation` SET `Key` = 'ErrorThreadTimeMinimum' WHERE `Key` = 'ErrorThreadTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyTimeMinimum' WHERE `Key` = 'ErrorReplyTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorBanAppealMessageLengthMinimum' WHERE `Key` = 'ErrorBanAppealMessageLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorBanAppealMessageLengthMaximum' WHERE `Key` = 'ErrorBanAppealMessageLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReportBoardReasonLengthMinimum' WHERE `Key` = 'ErrorReportBoardReasonLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReportBoardReasonLengthMaximum' WHERE `Key` = 'ErrorReportBoardReasonLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReportBoardIpMaximum' WHERE `Key` = 'ErrorReportBoardIpMax';
UPDATE `Translation` SET `Key` = 'ErrorReportBoardTimeMinimum' WHERE `Key` = 'ErrorReportBoardTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorReportSystemReasonLengthMinimum' WHERE `Key` = 'ErrorReportSystemReasonLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReportSystemReasonLengthMaximum' WHERE `Key` = 'ErrorReportSystemReasonLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReportSystemIpMaximum' WHERE `Key` = 'ErrorReportSystemIpMax';
UPDATE `Translation` SET `Key` = 'ErrorReportSystemTimeMinimum' WHERE `Key` = 'ErrorReportSystemTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadDeleteTimeMinimum' WHERE `Key` = 'ErrorThreadDeleteTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadDeleteTimeMaximum' WHERE `Key` = 'ErrorThreadDeleteTimeMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFileDeleteTimeMinimum' WHERE `Key` = 'ErrorThreadFileDeleteTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFileDeleteTimeMaximum' WHERE `Key` = 'ErrorThreadFileDeleteTimeMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyDeleteTimeMinimum' WHERE `Key` = 'ErrorReplyDeleteTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyDeleteTimeMaximum' WHERE `Key` = 'ErrorReplyDeleteTimeMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFileDeleteTimeMinimum' WHERE `Key` = 'ErrorReplyFileDeleteTimeMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFileDeleteTimeMaximum' WHERE `Key` = 'ErrorReplyFileDeleteTimeMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldNameLengthMinimum' WHERE `Key` = 'ErrorThreadFieldNameLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldNameLengthMaximum' WHERE `Key` = 'ErrorThreadFieldNameLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldEmailLengthMinimum' WHERE `Key` = 'ErrorThreadFieldEmailLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldEmailLengthMaximum' WHERE `Key` = 'ErrorThreadFieldEmailLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldSubjectLengthMinimum' WHERE `Key` = 'ErrorThreadFieldSubjectLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldSubjectLengthMaximum' WHERE `Key` = 'ErrorThreadFieldSubjectLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldPasswordLengthMinimum' WHERE `Key` = 'ErrorThreadFieldPasswordLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldPasswordLengthMaximum' WHERE `Key` = 'ErrorThreadFieldPasswordLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldMessageLengthMinimum' WHERE `Key` = 'ErrorThreadFieldMessageLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldMessageLengthMaximum' WHERE `Key` = 'ErrorThreadFieldMessageLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldMessageLineMaximum' WHERE `Key` = 'ErrorThreadFieldMessageLinesMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldMessageLinkMaximum' WHERE `Key` = 'ErrorThreadFieldMessageLinkMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldMessageMentionMaximum' WHERE `Key` = 'ErrorThreadFieldMessageMentionMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileSizeMinimum' WHERE `Key` = 'ErrorThreadFieldFileSizeMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileSizeMaximum' WHERE `Key` = 'ErrorThreadFieldFileSizeMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileNameLengthMinimum' WHERE `Key` = 'ErrorThreadFieldFileNameLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileNameLengthMaximum' WHERE `Key` = 'ErrorThreadFieldFileNameLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileImageWidthMinimum' WHERE `Key` = 'ErrorThreadFieldFileImageWidthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileImageWidthMaximum' WHERE `Key` = 'ErrorThreadFieldFileImageWidthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileImageHeightMinimum' WHERE `Key` = 'ErrorThreadFieldFileImageHeightMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileImageHeightMaximum' WHERE `Key` = 'ErrorThreadFieldFileImageHeightMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoDurationMinimum' WHERE `Key` = 'ErrorThreadFieldFileVideoDurationMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoDurationMaximum' WHERE `Key` = 'ErrorThreadFieldFileVideoDurationMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoWidthMinimum' WHERE `Key` = 'ErrorThreadFieldFileVideoWidthMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoWidthMaximum' WHERE `Key` = 'ErrorThreadFieldFileVideoWidthMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoHeightMinimum' WHERE `Key` = 'ErrorThreadFieldFileVideoHeightMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileVideoHeightMaximum' WHERE `Key` = 'ErrorThreadFieldFileVideoHeightMax';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileAudioDurationMinimum' WHERE `Key` = 'ErrorThreadFieldFileAudioDurationMin';
UPDATE `Translation` SET `Key` = 'ErrorThreadFieldFileAudioDurationMaximum' WHERE `Key` = 'ErrorThreadFieldFileAudioDurationMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldNameLengthMinimum' WHERE `Key` = 'ErrorReplyFieldNameLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldNameLengthMaximum' WHERE `Key` = 'ErrorReplyFieldNameLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldEmailLengthMinimum' WHERE `Key` = 'ErrorReplyFieldEmailLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldEmailLengthMaximum' WHERE `Key` = 'ErrorReplyFieldEmailLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldSubjectLengthMinimum' WHERE `Key` = 'ErrorReplyFieldSubjectLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldSubjectLengthMaximum' WHERE `Key` = 'ErrorReplyFieldSubjectLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldPasswordLengthMinimum' WHERE `Key` = 'ErrorReplyFieldPasswordLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldPasswordLengthMaximum' WHERE `Key` = 'ErrorReplyFieldPasswordLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldMessageLengthMinimum' WHERE `Key` = 'ErrorReplyFieldMessageLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldMessageLengthMaximum' WHERE `Key` = 'ErrorReplyFieldMessageLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldMessageLineMaximum' WHERE `Key` = 'ErrorReplyFieldMessageLinesMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldMessageLinkMaximum' WHERE `Key` = 'ErrorReplyFieldMessageLinkMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldMessageMentionMaximum' WHERE `Key` = 'ErrorReplyFieldMessageMentionMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileSizeMinimum' WHERE `Key` = 'ErrorReplyFieldFileSizeMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileSizeMaximum' WHERE `Key` = 'ErrorReplyFieldFileSizeMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileNameLengthMinimum' WHERE `Key` = 'ErrorReplyFieldFileNameLengthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileNameLengthMaximum' WHERE `Key` = 'ErrorReplyFieldFileNameLengthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileImageWidthMinimum' WHERE `Key` = 'ErrorReplyFieldFileImageWidthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileImageWidthMaximum' WHERE `Key` = 'ErrorReplyFieldFileImageWidthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileImageHeightMinimum' WHERE `Key` = 'ErrorReplyFieldFileImageHeightMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileImageHeightMaximum' WHERE `Key` = 'ErrorReplyFieldFileImageHeightMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoDurationMinimum' WHERE `Key` = 'ErrorReplyFieldFileVideoDurationMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoDurationMaximum' WHERE `Key` = 'ErrorReplyFieldFileVideoDurationMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoWidthMinimum' WHERE `Key` = 'ErrorReplyFieldFileVideoWidthMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoWidthMaximum' WHERE `Key` = 'ErrorReplyFieldFileVideoWidthMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoHeightMinimum' WHERE `Key` = 'ErrorReplyFieldFileVideoHeightMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileVideoHeightMaximum' WHERE `Key` = 'ErrorReplyFieldFileVideoHeightMax';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileAudioDurationMinimum' WHERE `Key` = 'ErrorReplyFieldFileAudioDurationMin';
UPDATE `Translation` SET `Key` = 'ErrorReplyFieldFileAudioDurationMaximum' WHERE `Key` = 'ErrorReplyFieldFileAudioDurationMax';

INSERT INTO `Translation` (`Language`, `Key`, `Value`) VALUES ('en', 'ErrorThreadFieldFileSpoiler', 'Thread file must support preview to use spoiler.');
INSERT INTO `Translation` (`Language`, `Key`, `Value`) VALUES ('en', 'ErrorReplyFieldFileSpoiler', 'Reply file must support preview to use spoiler.');
