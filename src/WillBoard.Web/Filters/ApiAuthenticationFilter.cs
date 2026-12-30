using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ApiAuthenticationFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var serviceProvider = context.HttpContext.RequestServices;

            var authenticationService = serviceProvider.GetRequiredService<AuthenticationService>();

            var isAuthenticated = await authenticationService.TryAuthenticateAsync(context.HttpContext);
            if (isAuthenticated == true)
            {
                return await next(context);
            }

            var applicationAreaType = context.HttpContext.GetApplicationAreaType();
            var errorService = serviceProvider.GetRequiredService<ErrorService>();
            return await errorService.ApiErrorAsync(applicationAreaType, new InternalError(401, TranslationKey.ErrorUnauthorized));
        }
    }
}
