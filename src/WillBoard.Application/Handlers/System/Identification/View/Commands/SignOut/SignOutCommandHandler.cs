using System.Threading;
using System.Threading.Tasks;
using Mediator;
using WillBoard.Core.Entities;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Managers;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Identification.View.Commands.SignOut
{
    public class SignOutCommandHandler : IRequestHandler<SignOutCommandHandlerRequest, Status<InternalError>>
    {
        private readonly AccountManager _accountManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly IAuthenticationCache _authenticationCache;

        public SignOutCommandHandler(AccountManager accountManager, IDateTimeProvider dateTimeProvider, IAuthenticationRepository authenticationRepository, IAuthenticationCache authenticationCache)
        {
            _accountManager = accountManager;
            _dateTimeProvider = dateTimeProvider;
            _authenticationRepository = authenticationRepository;
            _authenticationCache = authenticationCache;
        }

        public async ValueTask<Status<InternalError>> Handle(SignOutCommandHandlerRequest request, CancellationToken cancellationToken)
        {
            var account = _accountManager.GetAccount();
            var authentication = _accountManager.GetAuthentication();

            var expiredAuthentication = new Authentication(authentication);
            expiredAuthentication.Expiration = _dateTimeProvider.UtcNow;

            await _authenticationRepository.UpdateAsync(expiredAuthentication);

            await _authenticationCache.RemoveAsync(account.AccountId, authentication.AuthenticationId);
            await _authenticationCache.PurgeCollectionAsync(account.AccountId);

            return Status<InternalError>.SuccessStatus();
        }
    }
}
