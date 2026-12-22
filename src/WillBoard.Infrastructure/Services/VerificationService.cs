using System;
using System.Linq;
using System.Threading.Tasks;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;

namespace WillBoard.Infrastructure.Services
{
    public class VerificationService : IVerificationService
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IVerificationRepository _verificationRepository;
        private readonly IVerificationCache _verificationCache;
        private readonly IClassicCaptchaService _classicCaptchaService;
        private readonly IReCaptchaV2Service _reCaptchaV2Service;
        private readonly ITurnstileService _turnstileService;

        public VerificationService(IDateTimeProvider dateTimeProvider, IVerificationRepository verificationRepository, IVerificationCache verificationCache, IClassicCaptchaService classicCaptchaService, IReCaptchaV2Service reCaptchaV2Service, ITurnstileService turnstileService)
        {
            _dateTimeProvider = dateTimeProvider;
            _verificationRepository = verificationRepository;
            _verificationCache = verificationCache;
            _classicCaptchaService = classicCaptchaService;
            _reCaptchaV2Service = reCaptchaV2Service;
            _turnstileService = turnstileService;
        }

        public async Task<bool> CheckAsync(bool thread, IpVersion ipVersion, UInt128 ipNumber, Board board)
        {
            if (thread == true)
            {
                if (board.ThreadFieldVerificationMode == VerificationMode.Always)
                {
                    return true;
                }

                if (board.ThreadFieldVerificationMode == VerificationMode.Local || board.ThreadFieldVerificationMode == VerificationMode.Global)
                {
                    if (board.ThreadFieldVerificationMode == VerificationMode.Local)
                    {
                        var verificationCollection = await _verificationCache.GetBoardUnexpiredCollectionAsync(board.BoardId, ipVersion, ipNumber);

                        if (verificationCollection.Any(v => v.Expiration > _dateTimeProvider.UtcNow) == true)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    else if (board.ThreadFieldVerificationMode == VerificationMode.Global)
                    {
                        var verificationCollection = await _verificationCache.GetSystemUnexpiredCollectionAsync(ipVersion, ipNumber);

                        if (verificationCollection.Any(v => v.Expiration > _dateTimeProvider.UtcNow) == true)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            else
            {
                if (board.ReplyFieldVerificationMode == VerificationMode.Always)
                {
                    return true;
                }

                if (board.ReplyFieldVerificationMode == VerificationMode.Local || board.ReplyFieldVerificationMode == VerificationMode.Global)
                {
                    if (board.ReplyFieldVerificationMode == VerificationMode.Local)
                    {
                        var verificationCollection = await _verificationCache.GetBoardUnexpiredCollectionAsync(board.BoardId, ipVersion, ipNumber);

                        if (verificationCollection.Any(v => v.Expiration > _dateTimeProvider.UtcNow) == true)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    else if (board.ReplyFieldVerificationMode == VerificationMode.Global)
                    {
                        var verificationCollection = await _verificationCache.GetSystemUnexpiredCollectionAsync(ipVersion, ipNumber);

                        if (verificationCollection.Any(v => v.Expiration > _dateTimeProvider.UtcNow) == true)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public async Task<bool> VerifyAsync(bool thread, IpVersion ipVersion, UInt128 ipNumber, Board board, string key, string value)
        {
            if ((board.ReplyFieldVerificationMode == VerificationMode.None && thread == false) || (board.ThreadFieldVerificationMode == VerificationMode.None && thread == true))
            {
                return true;
            }

            if ((board.ReplyFieldVerificationMode == VerificationMode.Always && thread == false) || (board.ThreadFieldVerificationMode == VerificationMode.Always && thread == true))
            {
                var verifyTypeResult = await VerifyTypeAsync(board.FieldVerificationType, key, value, board.VerificationSecretKey);
                return verifyTypeResult;
            }
            else if ((board.ReplyFieldVerificationMode == VerificationMode.Local && thread == false) ||
                (board.ReplyFieldVerificationMode == VerificationMode.Global && thread == false) ||
                (board.ThreadFieldVerificationMode == VerificationMode.Local && thread == true) ||
                (board.ThreadFieldVerificationMode == VerificationMode.Global && thread == true))
            {
                var isVerificationRequired = await CheckAsync(thread, ipVersion, ipNumber, board);
                if (isVerificationRequired == false)
                {
                    return true;
                }

                var verifyTypeResult = await VerifyTypeAsync(board.FieldVerificationType, key, value, board.VerificationSecretKey);
                if (verifyTypeResult == false)
                {
                    return false;
                }

                var verification = new Verification
                {
                    VerificationId = Guid.NewGuid(),
                    IpNumber = ipNumber,
                    IpVersion = ipVersion,
                    Creation = _dateTimeProvider.UtcNow
                };

                if ((board.ThreadFieldVerificationMode == VerificationMode.Local && thread == true) || (board.ReplyFieldVerificationMode == VerificationMode.Local && thread == false))
                {
                    verification.BoardId = board.BoardId;
                    if (thread == true)
                    {
                        verification.Expiration = verification.Creation.AddSeconds(board.ThreadFieldVerificationLocalTime);
                    }
                    else
                    {
                        verification.Expiration = verification.Creation.AddSeconds(board.ReplyFieldVerificationLocalTime);
                    }
                }
                else
                {
                    verification.BoardId = null;
                    verification.Expiration = verification.Creation.AddSeconds(60 * 60 * 24);
                }

                await _verificationRepository.CreateAsync(verification);

                if (verification.BoardId is null)
                {
                    await _verificationCache.RemoveSystemUnexpiredCollectionAsync(verification.IpVersion, verification.IpNumber);
                }
                else
                {
                    await _verificationCache.RemoveBoardUnexpiredCollectionAsync(verification.BoardId, verification.IpVersion, verification.IpNumber);
                }

                return true;
            }

            return false;
        }

        private async Task<bool> VerifyTypeAsync(VerificationType verificationType, string key, string value, string verificationSecretKey)
        {
            if (verificationType == VerificationType.ClassicCaptcha)
            {
                if (string.IsNullOrEmpty(key) == true)
                {
                    return _classicCaptchaService.Verify(value, value);
                }
                else
                {
                    return _classicCaptchaService.Verify(key, value);
                }
            }
            else if (verificationType == VerificationType.ReCaptcha)
            {
                return await _reCaptchaV2Service.VerifyAsync(verificationSecretKey, value);
            }
            else if (verificationType == VerificationType.Turnstile)
            {
                return await _turnstileService.VerifyAsync(verificationSecretKey, value);
            }
            else
            {
                return false;
            }
        }
    }
}
