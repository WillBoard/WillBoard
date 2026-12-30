using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Constants;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Commands.SignIn
{
    public class SignInCommandHandler : IRequestHandler<SignInCommandHandlerRequest, Result<SignInCommandHandlerResponse, InternalError>>
    {
        private readonly IpManager _ipManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IConfigurationService _configurationService;
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly IAccountCache _accountCache;
        private readonly IAuthenticationCache _authenticationCache;
        private readonly IPasswordService _passwordService;
        private readonly IReCaptchaV2Service _reCaptchaV2Service;
        private readonly ITurnstileService _turnstileService;

        public SignInCommandHandler(
            IpManager ipManager,
            IDateTimeProvider dateTimeProvider,
            IConfigurationService configurationService,
            IAuthenticationRepository authenticationRepository,
            IAccountCache accountCache,
            IAuthenticationCache authenticationCache,
            IPasswordService passwordService,
            IReCaptchaV2Service reCaptchaV2Service,
            ITurnstileService turnstileService)
        {
            _ipManager = ipManager;
            _dateTimeProvider = dateTimeProvider;
            _configurationService = configurationService;
            _authenticationRepository = authenticationRepository;
            _accountCache = accountCache;
            _authenticationCache = authenticationCache;
            _passwordService = passwordService;
            _reCaptchaV2Service = reCaptchaV2Service;
            _turnstileService = turnstileService;
        }

        public async ValueTask<Result<SignInCommandHandlerResponse, InternalError>> Handle(SignInCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            if (_configurationService.Configuration.Administration.VerificationType == VerificationType.ReCaptcha)
            {
                var verificationResult = await _reCaptchaV2Service.VerifyAsync(_configurationService.Configuration.Administration.VerificationSecretKey, request.VerificationValue);
                if (verificationResult == false)
                {
                    return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorVerification));
                }
            }
            else if (_configurationService.Configuration.Administration.VerificationType == VerificationType.Turnstile)
            {
                var verificationResult = await _turnstileService.VerifyAsync(_configurationService.Configuration.Administration.VerificationSecretKey, request.VerificationValue);
                if (verificationResult == false)
                {
                    return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorVerification));
                }
            }

            if (request.Password is null || request.Password.Length < 8 || request.Password.Length > 64)
            {
                return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorPassword));
            }

            Account account = await _accountCache.GetAsync(request.AccountId);

            if (account is null)
            {
                return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorSignIn));
            }

            if (account.Active == false)
            {
                return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorSignIn));
            }

            if (_passwordService.VerifyPassword(account.Password, request.Password) == false)
            {
                return Result<SignInCommandHandlerResponse, InternalError>.ErrorResult(new InternalError(400, TranslationKey.ErrorSignIn));
            }

            var authentication = new Authentication()
            {
                AuthenticationId = Guid.NewGuid(),
                AccountId = account.AccountId,
                IpVersion = _ipManager.GetIpVersion(),
                IpNumber = _ipManager.GetIpNumber(),
                Creation = _dateTimeProvider.UtcNow,
                Expiration = _dateTimeProvider.UtcNow.AddDays(30),
                Name = request.Name
            };

            await _authenticationRepository.CreateAsync(authentication);
            await _authenticationCache.PurgeCollectionAsync(account.AccountId);
            await _authenticationCache.RemoveCountAsync(account.AccountId);

            var response = new SignInCommandHandlerResponse()
            {
                DataModel = authentication
            };

            return Result<SignInCommandHandlerResponse, InternalError>.ValueResult(response);

        }
    }
}
