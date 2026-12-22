using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;

namespace WillBoard.Web.Services
{
    public class AuthenticationService
    {
        public const string CookieName = "authentication";

        private readonly IpManager _ipManager;
        private readonly AccountManager _accountManager;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IAccountCache _accountCache;
        private readonly IAuthenticationCache _authenticationCache;
        private readonly IAuthorizationCache _authorizationCache;
        private readonly IAuthenticationTokenService _authenticationTokenService;

        public AuthenticationService(
            IpManager ipManager,
            AccountManager accountManager,
            IDateTimeProvider dateTimeProvider,
            IAccountCache accountCache,
            IAuthenticationCache authenticationCache,
            IAuthorizationCache authorizationCache,
            IAuthenticationTokenService authenticationTokenService)
        {
            _ipManager = ipManager;
            _accountManager = accountManager;
            _dateTimeProvider = dateTimeProvider;
            _accountCache = accountCache;
            _authenticationCache = authenticationCache;
            _authorizationCache = authorizationCache;
            _authenticationTokenService = authenticationTokenService;
        }

        public async Task<bool> TryAuthenticateAsync(HttpContext httpContext)
        {
            var isAuthenticated = await AuthenticateAsync(httpContext);
            if (isAuthenticated == true)
            {
                return true;
            }

            httpContext.Response.Cookies.Delete(CookieName);

            return false;
        }

        private async Task<bool> AuthenticateAsync(HttpContext httpContext)
        {
            var authenticationCookie = httpContext.Request.Cookies[CookieName];

            if (authenticationCookie is null || authenticationCookie.Length != 44)
            {
                return false;
            }

            if (_authenticationTokenService.TryDecode(authenticationCookie, out Guid accountId, out Guid guid) == false)
            {
                return false;
            }

            var account = await _accountCache.GetAsync(accountId);

            if (account is null || account.Active == false)
            {
                return false;
            }

            var authentication = await _authenticationCache.GetAsync(accountId, guid);

            if (authentication is null || authentication.AccountId != account.AccountId || authentication.Expiration <= _dateTimeProvider.UtcNow)
            {
                return false;
            }

            if (authentication.IpVersion != _ipManager.GetIpVersion() || authentication.IpNumber != _ipManager.GetIpNumber())
            {
                return false;
            }

            _accountManager.SetAccount(account);
            _accountManager.SetAuthentication(authentication);

            var authorizationCollection = await _authorizationCache.GetAccountCollectionAsync(account.AccountId);
            _accountManager.SetAuthorizationCollection(authorizationCollection);

            return true;
        }
    }
}
