using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.Extensions.Logging;
using WillBoard.Application.Models.DataModels;
using WillBoard.Core.Classes;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;
using WillBoard.Core.Services;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreatePost
{
    public class CreatePostCommandHandler : IRequestHandler<CreatePostCommandHandlerRequest, Result<CreatePostCommandHandlerResponse, InternalError>>
    {
        private const string RegexLine = @"\n";
        private const string RegexMention = @"\>\>([1-9][0-9]*)";
        private const string RegexLink = @"\<a(.)*?\>(.)*?\<\/a\>";

        private readonly ILogger _logger;
        private readonly IpManager _ipManager;
        private readonly BoardManager _boardManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPostRepository _postRepository;
        private readonly IBanCache _banCache;
        private readonly IPostCache _postCache;
        private readonly IPostService _postService;
        private readonly ILockManager _lockManager;
        private readonly IIpService _ipService;
        private readonly IStorageService _storageService;
        private readonly IFileService _fileService;
        private readonly IVerificationService _verificationService;
        private readonly ISynchronizationService _synchronizationService;
        private readonly MarkupService _markupService;

        public CreatePostCommandHandler(
            ILogger<CreatePostCommandHandler> logger,
            IpManager ipManager,
            BoardManager boardManager,
            IDateTimeProvider dateTimeProvider,
            IPostRepository postRepository,
            IBanCache banCache,
            IPostCache postCache,
            IPostService postService,
            ILockManager lockManager,
            IIpService ipService,
            IStorageService storageService,
            IFileService fileService,
            IVerificationService verificationService,
            ISynchronizationService synchronizationService,
            MarkupService markupService)
        {
            _logger = logger;
            _ipManager = ipManager;
            _boardManager = boardManager;
            _dateTimeProvider = dateTimeProvider;
            _postRepository = postRepository;
            _banCache = banCache;
            _postCache = postCache;
            _postService = postService;
            _lockManager = lockManager;
            _ipService = ipService;
            _storageService = storageService;
            _fileService = fileService;
            _verificationService = verificationService;
            _synchronizationService = synchronizationService;
            _markupService = markupService;
        }

        public async ValueTask<Result<CreatePostCommandHandlerResponse, InternalError>> Handle(CreatePostCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            if (request.Name is null)
            {
                request.Name = string.Empty;
            }

            if (request.Email is null)
            {
                request.Email = string.Empty;
            }

            if (request.Subject is null)
            {
                request.Subject = string.Empty;
            }

            if (request.Message is null)
            {
                request.Message = string.Empty;
            }

            if (request.Password is null)
            {
                request.Password = string.Empty;
            }

            if (request.VerificationKey is null)
            {
                request.VerificationKey = string.Empty;
            }

            if (request.VerificationValue is null)
            {
                request.VerificationValue = string.Empty;
            }

            var post = new Post();

            try
            {
                var board = _boardManager.GetBoard();

                if (board.PostAvailability == false)
                {
                    return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorPostAvailability));
                }

                post.BoardId = board.BoardId;
                post.ThreadId = request.ThreadId;
                post.IpVersion = _ipManager.GetIpVersion();
                post.IpNumber = _ipManager.GetIpNumber();
                post.UserAgent = request.UserAgent;

                post.Country = await _ipService.GetCountryIpAsync(post.IpVersion, post.IpNumber);

                if (post.IpVersion == IpVersion.IpVersion4)
                {
                    if (board.CountryIpVersion4BlockAvailability == true)
                    {
                        if (board.CountryIpVersion4BlockCollection.Any(cipv4b => cipv4b == post.Country) == true)
                        {
                            if (board.CountryIpVersion4ExclusionIpNumberCollection.Any(cipv4eipn => cipv4eipn == post.IpNumber) == false)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorCountryIpVersion4Block, post.Country));
                            }
                        }
                    }
                    if (board.BadIpVersion4BlockAvailability == true)
                    {
                        if (board.BadIpVersion4BlockExclusionIpNumberCollection.Any(bipv4beipn => bipv4beipn == post.IpNumber) == false)
                        {
                            var isBadIp = await _ipService.GetBadIpAsync(post.IpVersion, post.IpNumber);
                            if (isBadIp == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorBadIpVersion4Block));
                            }
                        }
                    }
                    if (board.DnsBlockListIpVersion4Availability == true)
                    {
                        if (board.DnsBlockListIpVersion4ExclusionIpNumberCollection.Any(dnsblipv4eipn => dnsblipv4eipn == post.IpNumber) == false)
                        {
                            var isListedInDnsBlockList = await _ipService.GetDnsBlockListIpVersion4Async(board.BoardId, (uint)post.IpNumber, board.DnsBlockListIpVersion4Collection, board.DnsBlockListIpVersion4Cache);
                            if (isListedInDnsBlockList == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorDnsBlockListIpVersion4));
                            }
                        }
                    }
                    if (board.ApiBlockListIpVersion4Availability == true)
                    {
                        if (board.ApiBlockListIpVersion4ExclusionIpNumberCollection.Any(apiblipv4eipn => apiblipv4eipn == post.IpNumber) == false)
                        {
                            var isListedInApiBlockList = await _ipService.GetApiBlockListIpVersion4Async(board.BoardId, (uint)post.IpNumber, board.ApiBlockListIpVersion4Collection, board.ApiBlockListIpVersion4Cache);
                            if (isListedInApiBlockList == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorApiBlockListIpVersion4));
                            }
                        }
                    }
                }

                if (post.IpVersion == IpVersion.IpVersion6)
                {
                    if (board.CountryIpVersion6BlockAvailability == true)
                    {
                        if (board.CountryIpVersion6BlockCollection.Any(cipv6b => cipv6b == post.Country) == true)
                        {
                            if (board.CountryIpVersion6ExclusionIpNumberCollection.Any(cipv6eipn => cipv6eipn == post.IpNumber) == false)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorCountryIpVersion6Block, post.Country));
                            }
                        }
                    }
                    if (board.BadIpVersion6BlockAvailability == true)
                    {
                        if (board.BadIpVersion6BlockExclusionIpNumberCollection.Any(bipv6beipn => bipv6beipn == post.IpNumber) == false)
                        {
                            var isBadIp = await _ipService.GetBadIpAsync(post.IpVersion, post.IpNumber);
                            if (isBadIp == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorBadIpVersion6Block));
                            }
                        }
                    }
                    if (board.DnsBlockListIpVersion6Availability == true)
                    {
                        if (board.DnsBlockListIpVersion6ExclusionIpNumberCollection.Any(dnsblipv6eipn => dnsblipv6eipn == post.IpNumber) == false)
                        {
                            var isListedInDnsBlockList = await _ipService.GetDnsBlockListIpVersion6Async(board.BoardId, post.IpNumber, board.DnsBlockListIpVersion6Collection, board.DnsBlockListIpVersion6Cache);
                            if (isListedInDnsBlockList == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorDnsBlockListIpVersion6));
                            }
                        }
                    }
                    if (board.ApiBlockListIpVersion6Availability == true)
                    {
                        if (board.ApiBlockListIpVersion6ExclusionIpNumberCollection.Any(apiblipv6eipn => apiblipv6eipn == post.IpNumber) == false)
                        {
                            var isListedInApiBlockList = await _ipService.GetApiBlockListIpVersion6Async(board.BoardId, post.IpNumber, board.ApiBlockListIpVersion6Collection, board.ApiBlockListIpVersion6Cache);
                            if (isListedInApiBlockList == true)
                            {
                                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorApiBlockListIpVersion6));
                            }
                        }
                    }
                }

                var globalBanCollection = await _banCache.GetSystemUnexpiredCollectionAsync(post.IpVersion, post.IpNumber);
                if (globalBanCollection.Any(b => (b.Expiration is null || b.Expiration > _dateTimeProvider.UtcNow) && b.ExclusionIpNumberCollection.Contains(post.IpNumber) == false) == true)
                {
                    return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorBan));
                }

                var localBanCollection = await _banCache.GetBoardUnexpiredCollectionAsync(board.BoardId, post.IpVersion, post.IpNumber);
                if (localBanCollection.Any(b => (b.Expiration is null || b.Expiration > _dateTimeProvider.UtcNow) && b.ExclusionIpNumberCollection.Contains(post.IpNumber) == false) == true)
                {
                    return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorBan));
                }

                var isVerified = await _verificationService.VerifyAsync(post.IsThread(), post.IpVersion, post.IpNumber, board, request.VerificationKey, request.VerificationValue);
                if (isVerified == false)
                {
                    return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorVerification));
                }

                if (post.IsThread() == true)
                {
                    var createResult = await CreateThread(request, board, post);

                    if (createResult.Success == false)
                    {
                        if (post.File == true)
                        {
                            _storageService.DeletePreviewFile(post.BoardId, post.FilePreviewName);
                            _storageService.DeleteSourceFile(post.BoardId, post.FileName);
                        }

                        return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(createResult.Error);
                    }
                }
                else
                {
                    var createResult = await CreateReply(request, board, post);

                    if (createResult.Success == false)
                    {
                        if (post.File == true)
                        {
                            _storageService.DeletePreviewFile(post.BoardId, post.FilePreviewName);
                            _storageService.DeleteSourceFile(post.BoardId, post.FileName);
                        }

                        return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(createResult.Error);
                    }
                }

                _postService.Adapt(board, post);
                await _postCache.AddAdaptedAsync(board, post);

                var presentationSynchronizationMessage = new PresentationSynchronizationMessage()
                {
                    Event = SynchronizationEvent.Create,
                    Data = new PostDataModel(post, board, false)
                };

                var inspectionSynchronizationMessage = new InspectionSynchronizationMessage()
                {
                    Event = SynchronizationEvent.Create,
                    Data = new PostDataModel(post, board, true)
                };

                _synchronizationService.Notify(presentationSynchronizationMessage, board.BoardId);
                _synchronizationService.Notify(inspectionSynchronizationMessage, board.BoardId);

                var createPostDataModel = new CreatePostDataModel()
                {
                    BoardId = post.BoardId,
                    PostId = post.PostId,
                    ThreadId = post.ThreadId
                };

                var response = new CreatePostCommandHandlerResponse()
                {
                    DataModel = createPostDataModel
                };

                return Result<CreatePostCommandHandlerResponse, InternalError>.ValueResult(response);
            }
            catch (Exception exception)
            {
                if (post.File == true)
                {
                    _storageService.DeletePreviewFile(post.BoardId, post.FilePreviewName);
                    _storageService.DeleteSourceFile(post.BoardId, post.FileName);
                }

                _logger.LogCritical(exception, "Exception occurred during {0}.", nameof(CreatePostCommandHandler));
                return Result<CreatePostCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorCreatePost));
            }
        }

        private async ValueTask<Status<InternalError>> CreateThread(CreatePostCommandHandlerRequest request, Core.Entities.Board board, Post post)
        {
            if (board.ThreadFieldNameAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Name) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldNameAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Name) == true)
                {
                    if (board.ThreadFieldNameRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldNameRequirement));
                    }
                }
                else
                {
                    if (request.Name.Length < board.ThreadFieldNameLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldNameLengthMinimum));
                    }
                    if (request.Name.Length > board.ThreadFieldNameLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldNameLengthMaximum));
                    }
                }
            }

            if (board.ThreadFieldEmailAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Email) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldEmailAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Email) == true)
                {
                    if (board.ThreadFieldEmailRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldEmailRequirement));
                    }
                }
                else
                {
                    if (request.Email.Length < board.ThreadFieldEmailLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldEmailLengthMinimum));
                    }
                    if (request.Email.Length > board.ThreadFieldEmailLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldEmailLengthMaximum));
                    }
                }
            }

            if (board.ThreadFieldSubjectAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Subject) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldSubjectAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Subject) == true)
                {
                    if (board.ThreadFieldSubjectRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldSubjectRequirement));
                    }
                }
                else
                {
                    if (request.Subject.Length < board.ThreadFieldSubjectLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldSubjectLengthMinimum));
                    }
                    if (request.Subject.Length > board.ThreadFieldSubjectLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldSubjectLengthMaximum));
                    }
                }
            }

            if (board.ThreadFieldPasswordAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Password) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldPasswordAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Password) == true)
                {
                    if (board.ThreadFieldPasswordRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldPasswordRequirement));
                    }
                }
                else
                {
                    if (request.Password.Length < board.ThreadFieldPasswordLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldPasswordLengthMinimum));
                    }
                    if (request.Password.Length > board.ThreadFieldPasswordLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldPasswordLengthMaximum));
                    }
                }
            }

            if (board.ThreadFieldMessageAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Message) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Message) == true)
                {
                    if (board.ThreadFieldMessageRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageRequirement));
                    }
                }
                else
                {
                    if (request.Message.Length < board.ThreadFieldMessageLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageLengthMinimum));
                    }
                    if (request.Message.Length > board.ThreadFieldMessageLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageLengthMaximum));
                    }

                    var lineMatchCollection = Regex.Matches(request.Message, RegexLine);
                    if (lineMatchCollection.Count > board.ThreadFieldMessageLineMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageLineMaximum));
                    }
                }
            }

            if (board.ThreadFieldFileAvailability == false)
            {
                if (request.File is not null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileAvailability));
                }
            }
            else
            {
                if (request.File is null)
                {
                    if (board.ThreadFieldFileRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileRequirement));
                    }
                }
                else
                {
                    if (request.File.Length < board.ThreadFieldFileSizeMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileSizeMinimum));
                    }
                    if (request.File.Length > board.ThreadFieldFileSizeMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileSizeMaximum));
                    }
                    if (request.File.FileName.Length < 1)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileNameLengthMinimum));
                    }
                    if (request.File.FileName.Length > 255)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileNameLengthMaximum));
                    }

                    post.FileMimeType = _fileService.GetMimeType(request.File);
                    if (board.ThreadFieldFileTypeCollection.Contains(post.FileMimeType) == false)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileType));
                    }
                }
            }

            post.Creation = _dateTimeProvider.UtcNow;
            post.Bump = post.Creation;

            var postLatest = await _postCache.GetAdaptedThreadLastByIpNumberAsync(board, post.IpVersion, post.IpNumber);
            if (postLatest is not null)
            {
                var threadTimeMinimum = postLatest.Creation.AddSeconds(board.ThreadTimeMinimum);
                if (post.Creation < threadTimeMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadTimeMinimum));
                }
            }

            post.Name = request.Name;
            post.Email = request.Email;
            post.Subject = request.Subject;
            post.MessageStatic = _markupService.MarkupStaticCustomEncode(_markupService.MarkupStaticEncode(request.Message), board.MarkupStaticCustomCollection);
            post.MessageRaw = request.Message;
            post.Password = request.Password;

            post.UserId = IdentifierUtility.Generate(10);

            var linkMatchCollection = Regex.Matches(post.MessageStatic, RegexLink);
            if (linkMatchCollection.Count > board.ThreadFieldMessageLinkMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageLinkMaximum));
            }

            var boardMentionMatchCollection = Regex.Matches(post.MessageStatic, RegexMention);
            if (boardMentionMatchCollection.Count > board.ThreadFieldMessageMentionMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldMessageMentionMaximum));
            }

            GenerateOutcomingMentionCollection(post);

            if (board.ThreadFieldOptionSpoilerAvailability == true && request.OptionSpoiler == true)
            {
                post.FileSpoiler = true;
            }

            if (board.ThreadFieldOptionSageAvailability == true && request.OptionSage == true || post.Email == "sage")
            {
                post.Sage = true;
                post.Email = "sage";
            }

            if (board.ThreadFieldOptionUserIdAvailability == true && request.OptionUserId == true)
            {
                post.ForceUserId = true;
            }

            if (board.ThreadFieldOptionCountryAvailability == true && request.OptionCountry == true)
            {
                post.ForceCountry = true;
            }

            if (request.File is not null)
            {
                post.FileHash = _fileService.GetMd5(request.File);
                if (board.ThreadFieldFileOriginality == true)
                {
                    var postWithFileHash = await _postCache.GetAdaptedByFileHashAsync(board, post.FileHash);
                    if (postWithFileHash is not null)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileOriginality));
                    }
                }

                var resultFile = await _fileService.AddFileAsync(board, post, request.File);

                if (resultFile.Success == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, resultFile.Error));
                }
            }

            using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
            {
                post.Creation = _dateTimeProvider.UtcNow;
                post.Bump = post.Creation;

                var postLatestLock = await _postRepository.ReadThreadLastByIpAsync(board.BoardId, post.IpVersion, post.IpNumber);
                if (postLatestLock is not null)
                {
                    var threadTimeMinimum = postLatestLock.Creation.AddSeconds(board.ThreadTimeMinimum);
                    if (post.Creation < threadTimeMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadTimeMinimum));
                    }
                }

                if (board.ThreadFieldFileOriginality == true && request.File is not null)
                {
                    var postWithFileHashLock = await _postRepository.ReadByFileHashAsync(board.BoardId, post.FileHash);
                    if (postWithFileHashLock is not null)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorThreadFieldFileOriginality));
                    }
                }

                await _postService.CreateAsync(post);

                var unmarkedExcessiveThreadCollection = await _postRepository.ReadUnmarkedExcessiveThreadCollectionAsync(board.BoardId, board.PageMaximum * board.PageThreadMaximum);

                var excessive = _dateTimeProvider.UtcNow;

                foreach (var unmarkedExcessiveThread in unmarkedExcessiveThreadCollection)
                {
                    await _postRepository.UpdateExcessiveAsync(unmarkedExcessiveThread.BoardId, unmarkedExcessiveThread.PostId, excessive);
                    await _postCache.UpdateAdaptedExcessiveAsync(board, unmarkedExcessiveThread.PostId, excessive);
                }
            }

            return Status<InternalError>.SuccessStatus();
        }

        private async ValueTask<Status<InternalError>> CreateReply(CreatePostCommandHandlerRequest request, Core.Entities.Board board, Post post)
        {
            if (board.ReplyFieldNameAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Name) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldNameAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Name) == true)
                {
                    if (board.ReplyFieldNameRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldNameRequirement));
                    }
                }
                else
                {
                    if (request.Name.Length < board.ReplyFieldNameLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldNameLengthMinimum));
                    }
                    if (request.Name.Length > board.ReplyFieldNameLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldNameLengthMaximum));
                    }
                }
            }

            if (board.ReplyFieldEmailAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Email) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldEmailAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Email) == true)
                {
                    if (board.ReplyFieldEmailRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldEmailRequirement));
                    }
                }
                else
                {
                    if (request.Email.Length < board.ReplyFieldEmailLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldEmailLengthMinimum));
                    }
                    if (request.Email.Length > board.ReplyFieldEmailLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldEmailLengthMaximum));
                    }
                }
            }

            if (board.ReplyFieldSubjectAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Subject) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldSubjectAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Subject) == true)
                {
                    if (board.ReplyFieldSubjectRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldSubjectRequirement));
                    }
                }
                else
                {
                    if (request.Subject.Length < board.ReplyFieldSubjectLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldSubjectLengthMinimum));
                    }
                    if (request.Subject.Length > board.ReplyFieldSubjectLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldSubjectLengthMaximum));
                    }
                }
            }

            if (board.ReplyFieldPasswordAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Password) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldPasswordAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Password) == true)
                {
                    if (board.ReplyFieldPasswordRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldPasswordRequirement));
                    }
                }
                else
                {
                    if (request.Password.Length < board.ReplyFieldPasswordLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldPasswordLengthMinimum));
                    }
                    if (request.Password.Length > board.ReplyFieldPasswordLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldPasswordLengthMaximum));
                    }
                }
            }

            if (board.ReplyFieldMessageAvailability == false)
            {
                if (string.IsNullOrEmpty(request.Message) == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageAvailability));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(request.Message) == true)
                {
                    if (board.ReplyFieldMessageRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageRequirement));
                    }
                }
                else
                {
                    if (request.Message.Length < board.ReplyFieldMessageLengthMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageLengthMinimum));
                    }
                    if (request.Message.Length > board.ReplyFieldMessageLengthMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageLengthMaximum));
                    }

                    var lineMatchCollection = Regex.Matches(request.Message, RegexLine);
                    if (lineMatchCollection.Count > board.ReplyFieldMessageLineMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageLineMaximum));
                    }
                }
            }

            if (board.ReplyFieldFileAvailability == false)
            {
                if (request.File is not null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileAvailability));
                }
            }
            else
            {
                if (request.File is null)
                {
                    if (board.ReplyFieldFileRequirement == true)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileRequirement));
                    }
                }
                else
                {
                    if (request.File.Length < board.ReplyFieldFileSizeMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileSizeMinimum));
                    }
                    if (request.File.Length > board.ReplyFieldFileSizeMaximum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileSizeMaximum));
                    }
                    if (request.File.FileName.Length < 1)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileNameLengthMinimum));
                    }
                    if (request.File.FileName.Length > 255)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileNameLengthMaximum));
                    }

                    post.FileMimeType = _fileService.GetMimeType(request.File);
                    if (board.ReplyFieldFileTypeCollection.Contains(post.FileMimeType) == false)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileType));
                    }
                }
            }

            post.Creation = _dateTimeProvider.UtcNow;

            var adaptedThread = await _postCache.GetAdaptedAsync(board, request.ThreadId.Value);

            if (adaptedThread is null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyNotFoundThread));
            }

            if (adaptedThread.IsThread() == false)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyNotFoundThread));
            }

            if (adaptedThread.ReplyLock == true)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyThreadReplyLock));
            }

            if (adaptedThread.Excessive is not null)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyThreadExcessive));
            }

            var adaptedReplyLast = await _postCache.GetAdaptedReplyLastByIpNumberAsync(board, post.IpVersion, post.IpNumber);
            if (adaptedReplyLast is not null)
            {
                var replyTimeMinimum = adaptedReplyLast.Creation.AddSeconds(board.ReplyTimeMinimum);
                if (post.Creation < replyTimeMinimum)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyTimeMinimum));
                }
            }

            post.Name = request.Name;
            post.Email = request.Email;
            post.Subject = request.Subject;
            post.MessageStatic = _markupService.MarkupStaticCustomEncode(_markupService.MarkupStaticEncode(request.Message), board.MarkupStaticCustomCollection);
            post.MessageRaw = request.Message;
            post.Password = request.Password;

            var linkMatchCollection = Regex.Matches(post.MessageStatic, RegexLink);
            if (linkMatchCollection.Count > board.ReplyFieldMessageLinkMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageLinkMaximum));
            }

            var boardMentionMatchCollection = Regex.Matches(post.MessageStatic, RegexMention);
            if (boardMentionMatchCollection.Count > board.ReplyFieldMessageMentionMaximum)
            {
                return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldMessageMentionMaximum));
            }

            GenerateOutcomingMentionCollection(post);

            if (board.ReplyFieldOptionSpoilerAvailability == true && request.OptionSpoiler == true)
            {
                post.FileSpoiler = true;
            }

            if (board.ReplyFieldOptionSageAvailability == true && request.OptionSage == true || post.Email == "sage")
            {
                post.Sage = true;
                post.Email = "sage";
            }

            if (request.File is not null)
            {
                post.FileHash = _fileService.GetMd5(request.File);
                if (board.ReplyFieldFileOriginality == true)
                {
                    var postWithFileHash = await _postCache.GetAdaptedByFileHashAsync(board, post.FileHash);
                    if (postWithFileHash is not null)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileOriginality));
                    }
                }

                var resultFile = await _fileService.AddFileAsync(board, post, request.File);
                if (resultFile.Success == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, resultFile.Error));
                }
            }

            using (await _lockManager.GetPostLockAsync($"Database_{board.BoardId}"))
            {
                post.Creation = _dateTimeProvider.UtcNow;

                var thread = await _postRepository.ReadAsync(board.BoardId, request.ThreadId.Value);

                if (thread is null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyNotFoundThread));
                }

                if (thread.IsThread() == false)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyNotFoundThread));
                }

                if (thread.ReplyLock == true)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyThreadReplyLock));
                }

                if (thread.Excessive is not null)
                {
                    return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyThreadExcessive));
                }

                var replyLast = await _postRepository.ReadReplyLastByIpAsync(board.BoardId, post.IpVersion, post.IpNumber);
                if (replyLast is not null)
                {
                    var replyTimeMinimum = replyLast.Creation.AddSeconds(board.ReplyTimeMinimum);
                    if (post.Creation < replyTimeMinimum)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyTimeMinimum));
                    }
                }

                if (board.ReplyFieldFileOriginality == true && request.File is not null)
                {
                    var postWithFileHash = await _postRepository.ReadByFileHashAsync(board.BoardId, post.FileHash);
                    if (postWithFileHash is not null)
                    {
                        return Status<InternalError>.ErrorStatus(new InternalError(400, TranslationKey.ErrorReplyFieldFileOriginality));
                    }
                }

                if (thread.IpVersion == post.IpVersion && thread.IpNumber == post.IpNumber)
                {
                    post.UserId = thread.UserId;
                }
                else if (replyLast is not null && replyLast.ThreadId == thread.PostId)
                {
                    post.UserId = replyLast.UserId;
                }
                else
                {
                    var postUserId = await _postCache.GetAdaptedReplyUserIdAsync(board, request.ThreadId.Value, post.IpVersion, post.IpNumber);

                    if (postUserId is null)
                    {
                        post.UserId = IdentifierUtility.Generate(10);
                    }
                    else
                    {
                        post.UserId = postUserId.UserId;
                    }
                }

                if (thread.BumpLock == true || thread.ReplyCount >= board.ThreadBumpLockReplyMaximum || thread.Creation.AddSeconds(board.ThreadBumpLockTimeMaximum) < post.Creation)
                {
                    post.Sage = true;
                }

                if (thread.ForceUserId == true)
                {
                    post.ForceUserId = true;
                }

                if (thread.ForceCountry == true)
                {
                    post.ForceCountry = true;
                }

                await _postService.CreateAsync(post);
            }

            return Status<InternalError>.SuccessStatus();
        }

        private static void GenerateOutcomingMentionCollection(Post post)
        {
            var mentionCollection = new List<PostMention>();
            var boardMentionMatchCollection = Regex.Matches(post.MessageStatic, RegexMention);
            foreach (Match boardMentionMatch in boardMentionMatchCollection)
            {
                if (int.TryParse(boardMentionMatch.Groups[1].Value, out int quotelinkPostId) == true)
                {
                    var mention = new PostMention()
                    {
                        IncomingBoardId = post.BoardId,
                        IncomingPostId = quotelinkPostId
                    };

                    if (mentionCollection.Any(pm => pm.IncomingBoardId == mention.IncomingBoardId && pm.IncomingPostId == mention.IncomingPostId) == false)
                    {
                        mentionCollection.Add(mention);
                    }
                }
            }
            post.OutcomingPostMentionCollection = mentionCollection;
        }
    }
}
