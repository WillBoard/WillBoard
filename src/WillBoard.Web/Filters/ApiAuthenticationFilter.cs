using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Consts;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ApiAuthenticationFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var services = context.HttpContext.RequestServices;

            var authenticationService = services.GetRequiredService<AuthenticationService>();

            if (await authenticationService.TryAuthenticateAsync(context.HttpContext))
            {
                return await next(context);
            }

            var applicationAreaType = context.HttpContext.GetApplicationAreaType();
            var errorService = services.GetRequiredService<ErrorService>();
            return await errorService.ApiErrorAsync(applicationAreaType, new InternalError(401, TranslationKey.ErrorUnauthorized));
        }
    }
}
