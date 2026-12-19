using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ViewAuthenticationFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var authenticationService = context.HttpContext.RequestServices.GetRequiredService<AuthenticationService>();

            if (await authenticationService.TryAuthenticateAsync(context.HttpContext))
            {
                return await next(context);
            }

            return Results.RedirectToRoute("System.Identification.View.SignIn");
        }
    }
}
