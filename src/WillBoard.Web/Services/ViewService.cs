using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;

namespace WillBoard.Web.Services
{
    public class ViewService
    {
        private readonly AccountManager _accountManager;
        private readonly BoardManager _boardManager;
        private readonly ILocalizationService _localizationService;

        private readonly JsonWriterOptions _jsonWriterOptions = new JsonWriterOptions
        {
            Indented = true
        };

        public ViewService(AccountManager accountManager, BoardManager boardManager, ILocalizationService localizationService)
        {
            _accountManager = accountManager;
            _boardManager = boardManager;
            _localizationService = localizationService;
        }

        public string GenerateViewConfiguration(BoardViewType boardViewType, bool boardSynchronization)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, _jsonWriterOptions))
                {
                    writer.WriteStartObject();
                    writer.WriteNumber("boardViewType", (uint)boardViewType);
                    writer.WriteBoolean("boardSynchronization", boardSynchronization);

                    writer.WriteEndObject();
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public string GenerateBoardConfiguration()
        {
            var board = _boardManager.GetBoard();

            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, _jsonWriterOptions))
                {
                    writer.WriteStartObject();
                    writer.WriteString("boardId", board.BoardId);
                    writer.WriteString("name", board.Name);
                    writer.WriteBoolean("onlineCounterAvailability", board.OnlineCounterAvailability);

                    writer.WriteStartObject("cssThemeCollection");
                    foreach (var cssTheme in board.CssThemeCollection)
                    {
                        writer.WriteStartObject(cssTheme.ThemeId);
                        writer.WriteString("name", cssTheme.Name);
                        writer.WriteString("path", cssTheme.Path);
                        writer.WriteEndObject();
                    }
                    writer.WriteEndObject();

                    writer.WriteNumber("threadFilePreviewHeightMaximum", board.ThreadFilePreviewHeightMaximum);
                    writer.WriteNumber("threadFilePreviewWidthMaximum", board.ThreadFilePreviewWidthMaximum);
                    writer.WriteNumber("replyFilePreviewHeightMaximum", board.ReplyFilePreviewHeightMaximum);
                    writer.WriteNumber("replyFilePreviewWidthMaximum", board.ReplyFilePreviewWidthMaximum);

                    writer.WriteNumber("fieldVerificationType", (int)board.FieldVerificationType);

                    writer.WriteNumber("threadReplyPreviewMaximum", board.ThreadReplyPreviewMaximum);
                    writer.WriteNumber("threadPinReplyPreviewMaximum", board.ThreadPinReplyPreviewMaximum);

                    writer.WriteBoolean("synchronizationBoard", board.SynchronizationBoardAvailability);
                    writer.WriteBoolean("synchronizationThread", board.SynchronizationThreadAvailability);

                    writer.WriteNumber("threadTimeMinimum", board.ThreadTimeMinimum);
                    writer.WriteNumber("replyTimeMinimum", board.ReplyTimeMinimum);

                    writer.WriteStartObject("fieldCollection");

                    writer.WriteStartArray("thread");

                    writer.WriteStartObject();
                    writer.WriteString("name", "name");
                    writer.WriteBoolean("availability", board.ThreadFieldNameAvailability);
                    if (board.ThreadFieldNameAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldNameRequirement);
                        writer.WriteNumber("lengthMinimum", board.ThreadFieldNameLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ThreadFieldNameLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "email");
                    writer.WriteBoolean("availability", board.ThreadFieldEmailAvailability);
                    if (board.ThreadFieldEmailAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldEmailRequirement);
                        writer.WriteNumber("lengthMinimum", board.ThreadFieldEmailLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ThreadFieldEmailLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "subject");
                    writer.WriteBoolean("availability", board.ThreadFieldSubjectAvailability);
                    if (board.ThreadFieldSubjectAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldSubjectRequirement);
                        writer.WriteNumber("lengthMinimum", board.ThreadFieldSubjectLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ThreadFieldSubjectLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "message");
                    writer.WriteBoolean("availability", board.ThreadFieldMessageAvailability);
                    if (board.ThreadFieldMessageAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldMessageRequirement);
                        writer.WriteNumber("lengthMinimum", board.ThreadFieldMessageLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ThreadFieldMessageLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "file");
                    writer.WriteBoolean("availability", board.ThreadFieldFileAvailability);
                    if (board.ThreadFieldFileAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldFileRequirement);
                        writer.WriteString("typeCollection", string.Join(", ", board.ThreadFieldFileTypeCollection));
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "password");
                    writer.WriteBoolean("availability", board.ThreadFieldPasswordAvailability);
                    if (board.ThreadFieldPasswordAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ThreadFieldPasswordRequirement);
                        writer.WriteNumber("lengthMinimum", board.ThreadFieldPasswordLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ThreadFieldPasswordLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteEndArray();

                    writer.WriteStartArray("reply");

                    writer.WriteStartObject();
                    writer.WriteString("name", "name");
                    writer.WriteBoolean("availability", board.ReplyFieldNameAvailability);
                    if (board.ReplyFieldNameAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldNameRequirement);
                        writer.WriteNumber("lengthMinimum", board.ReplyFieldNameLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ReplyFieldNameLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "email");
                    writer.WriteBoolean("availability", board.ReplyFieldEmailAvailability);
                    if (board.ReplyFieldEmailAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldEmailRequirement);
                        writer.WriteNumber("lengthMinimum", board.ReplyFieldEmailLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ReplyFieldEmailLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "subject");
                    writer.WriteBoolean("availability", board.ReplyFieldSubjectAvailability);
                    if (board.ReplyFieldSubjectAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldSubjectRequirement);
                        writer.WriteNumber("lengthMinimum", board.ReplyFieldSubjectLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ReplyFieldSubjectLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "message");
                    writer.WriteBoolean("availability", board.ReplyFieldMessageAvailability);
                    if (board.ReplyFieldMessageAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldMessageRequirement);
                        writer.WriteNumber("lengthMinimum", board.ReplyFieldMessageLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ReplyFieldMessageLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "file");
                    writer.WriteBoolean("availability", board.ReplyFieldFileAvailability);
                    if (board.ReplyFieldFileAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldFileRequirement);
                        writer.WriteString("typeCollection", string.Join(", ", board.ReplyFieldFileTypeCollection));
                    }
                    writer.WriteEndObject();

                    writer.WriteStartObject();
                    writer.WriteString("name", "password");
                    writer.WriteBoolean("availability", board.ReplyFieldPasswordAvailability);
                    if (board.ReplyFieldPasswordAvailability == true)
                    {
                        writer.WriteBoolean("requirement", board.ReplyFieldPasswordRequirement);
                        writer.WriteNumber("lengthMinimum", board.ReplyFieldPasswordLengthMinimum);
                        writer.WriteNumber("lengthMaximum", board.ReplyFieldPasswordLengthMaximum);
                    }
                    writer.WriteEndObject();

                    writer.WriteEndArray();

                    writer.WriteEndObject();

                    writer.WriteEndObject();
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public async Task<string> GenerateLocalization()
        {
            var board = _boardManager.GetBoard();

            var newThread = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.NewThread);
            var reply = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Reply);
            var replyIn = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.ReplyIn);
            var hide = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Hide);
            var show = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Show);
            var delete = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Delete);
            var post = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Post);
            var file = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.File);
            var replyOmitted = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.ReplyOmitted);
            var replyExpanded = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.ReplyExpanded);
            var repliesOmitted = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.RepliesOmitted);
            var repliesExpanded = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.RepliesExpanded);
            var curb = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Curb);
            var uncurb = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Uncurb);
            var options = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Options);
            var fileDeleted = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.FileDeleted);
            var report = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Report);
            var yes = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Yes);
            var no = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.No);
            var name = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Name);
            var subject = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Subject);
            var email = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Email);
            var password = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Password);
            var message = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Message);
            var captcha = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Captcha);
            var hidePreview = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.HidePreview);
            var unhidePreview = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.UnhidePreview);
            var longContentOmitted = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.LongContentOmitted);
            var longContentExpanded = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.LongContentExpanded);
            var watch = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Watch);
            var unwatch = await _localizationService.GetLocalizationAsync(board.Language, TranslationKey.Unwatch);

            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, _jsonWriterOptions))
                {
                    writer.WriteStartObject();
                    writer.WriteString(nameof(newThread), newThread);
                    writer.WriteString(nameof(reply), reply);
                    writer.WriteString(nameof(replyIn), replyIn);
                    writer.WriteString(nameof(hide), hide);
                    writer.WriteString(nameof(show), show);
                    writer.WriteString(nameof(delete), delete);
                    writer.WriteString(nameof(post), post);
                    writer.WriteString(nameof(file), file);
                    writer.WriteString(nameof(replyOmitted), replyOmitted);
                    writer.WriteString(nameof(replyExpanded), replyExpanded);
                    writer.WriteString(nameof(repliesOmitted), repliesOmitted);
                    writer.WriteString(nameof(repliesExpanded), repliesExpanded);
                    writer.WriteString(nameof(curb), curb);
                    writer.WriteString(nameof(uncurb), uncurb);
                    writer.WriteString(nameof(options), options);
                    writer.WriteString(nameof(fileDeleted), fileDeleted);
                    writer.WriteString(nameof(report), report);
                    writer.WriteString(nameof(yes), yes);
                    writer.WriteString(nameof(no), no);
                    writer.WriteString(nameof(name), name);
                    writer.WriteString(nameof(subject), subject);
                    writer.WriteString(nameof(email), email);
                    writer.WriteString(nameof(password), password);
                    writer.WriteString(nameof(message), message);
                    writer.WriteString(nameof(captcha), captcha);
                    writer.WriteString(nameof(hidePreview), hidePreview);
                    writer.WriteString(nameof(unhidePreview), unhidePreview);
                    writer.WriteString(nameof(longContentOmitted), longContentOmitted);
                    writer.WriteString(nameof(longContentExpanded), longContentExpanded);
                    writer.WriteString(nameof(watch), watch);
                    writer.WriteString(nameof(unwatch), unwatch);
                    writer.WriteEndObject();
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public string GenerateAccount()
        {
            var account = _accountManager.GetAccount();

            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, _jsonWriterOptions))
                {
                    writer.WriteStartObject();

                    writer.WriteString("accountId", account.AccountId);
                    writer.WriteNumber("type", (int)account.Type);

                    writer.WriteEndObject();
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public string GenerateAuthorization()
        {
            var account = _accountManager.GetAccount();
            var board = _boardManager.GetBoard();

            var permissionReportRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionReportRead);
            var permissionReportDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionReportDelete);

            var permissionBanRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanRead);
            var permissionBanCreate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanCreate);
            var permissionBanUpdate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanUpdate);
            var permissionBanDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanDelete);

            var permissionBanAppealRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanAppealRead);
            var permissionBanAppealAccept = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanAppealAccept);
            var permissionBanAppealReject = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBanAppealReject);

            var permissionIpRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionIpRead);
            var permissionIpDeletePosts = _accountManager.CheckPermission(board.BoardId, a => a.PermissionIpDeletePosts);

            var permissionPostEdit = _accountManager.CheckPermission(board.BoardId, a => a.PermissionPostEdit);
            var permissionPostDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionPostDelete);
            var permissionPostDeleteFile = _accountManager.CheckPermission(board.BoardId, a => a.PermissionPostDeleteFile);

            var permissionThreadReplyLock = _accountManager.CheckPermission(board.BoardId, a => a.PermissionThreadReplyLock);
            var permissionThreadBumpLock = _accountManager.CheckPermission(board.BoardId, a => a.PermissionThreadBumpLock);
            var permissionThreadExcessive = _accountManager.CheckPermission(board.BoardId, a => a.PermissionThreadExcessive);
            var permissionThreadPin = _accountManager.CheckPermission(board.BoardId, a => a.PermissionThreadPin);
            var permissionThreadCopy = _accountManager.CheckPermission(board.BoardId, a => a.PermissionThreadCopy);

            var permissionAuthorizationRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionAuthorizationRead);
            var permissionAuthorizationUpdate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionAuthorizationUpdate);
            var permissionAuthorizationDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionAuthorizationDelete);

            var permissionInvitationRead = _accountManager.CheckPermission(board.BoardId, a => a.PermissionInvitationRead);
            var permissionInvitationCreate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionInvitationCreate);
            var permissionInvitationUpdate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionInvitationUpdate);
            var permissionInvitationDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionInvitationDelete);

            var permissionBoardView = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardView);
            var permissionBoardUpdate = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardUpdate);
            var permissionBoardDelete = _accountManager.CheckPermission(board.BoardId, a => a.PermissionBoardDelete);

            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, _jsonWriterOptions))
                {
                    writer.WriteStartObject();

                    writer.WriteBoolean(nameof(permissionReportRead), permissionReportRead);
                    writer.WriteBoolean(nameof(permissionReportDelete), permissionReportDelete);

                    writer.WriteBoolean(nameof(permissionBanRead), permissionBanRead);
                    writer.WriteBoolean(nameof(permissionBanCreate), permissionBanCreate);
                    writer.WriteBoolean(nameof(permissionBanUpdate), permissionBanUpdate);
                    writer.WriteBoolean(nameof(permissionBanDelete), permissionBanDelete);

                    writer.WriteBoolean(nameof(permissionBanAppealRead), permissionBanAppealRead);
                    writer.WriteBoolean(nameof(permissionBanAppealAccept), permissionBanAppealAccept);
                    writer.WriteBoolean(nameof(permissionBanAppealReject), permissionBanAppealReject);

                    writer.WriteBoolean(nameof(permissionIpRead), permissionIpRead);
                    writer.WriteBoolean(nameof(permissionIpDeletePosts), permissionIpDeletePosts);

                    writer.WriteBoolean(nameof(permissionPostEdit), permissionPostEdit);
                    writer.WriteBoolean(nameof(permissionPostDelete), permissionPostDelete);
                    writer.WriteBoolean(nameof(permissionPostDeleteFile), permissionPostDeleteFile);

                    writer.WriteBoolean(nameof(permissionThreadReplyLock), permissionThreadReplyLock);
                    writer.WriteBoolean(nameof(permissionThreadBumpLock), permissionThreadBumpLock);
                    writer.WriteBoolean(nameof(permissionThreadExcessive), permissionThreadExcessive);
                    writer.WriteBoolean(nameof(permissionThreadPin), permissionThreadPin);
                    writer.WriteBoolean(nameof(permissionThreadCopy), permissionThreadCopy);

                    writer.WriteBoolean(nameof(permissionAuthorizationRead), permissionAuthorizationRead);
                    writer.WriteBoolean(nameof(permissionAuthorizationUpdate), permissionAuthorizationUpdate);
                    writer.WriteBoolean(nameof(permissionAuthorizationDelete), permissionAuthorizationDelete);

                    writer.WriteBoolean(nameof(permissionInvitationRead), permissionInvitationRead);
                    writer.WriteBoolean(nameof(permissionInvitationCreate), permissionInvitationCreate);
                    writer.WriteBoolean(nameof(permissionInvitationUpdate), permissionInvitationUpdate);
                    writer.WriteBoolean(nameof(permissionInvitationDelete), permissionInvitationDelete);

                    writer.WriteBoolean(nameof(permissionBoardView), permissionBoardView);
                    writer.WriteBoolean(nameof(permissionBoardUpdate), permissionBoardUpdate);
                    writer.WriteBoolean(nameof(permissionBoardDelete), permissionBoardDelete);

                    writer.WriteEndObject();
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }
}
