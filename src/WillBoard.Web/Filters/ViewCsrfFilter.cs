using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ViewCsrfFilter : IEndpointFilter
    {
        private readonly Csrf _csrf;

        public ViewCsrfFilter(Csrf csrf)
        {
            _csrf = csrf;
        }

        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            if (_csrf == Csrf.Set)
            {
                CsrfService.Ensure(context.HttpContext);
            }

            if (_csrf == Csrf.Check)
            {
                var isValidated = await CsrfService.ValidateAsync(context.HttpContext);
                if (isValidated == false)
                {
                    var applicationAreaType = context.HttpContext.GetApplicationAreaType();
                    var errorService = context.HttpContext.RequestServices.GetRequiredService<ErrorService>();
                    return await errorService.ViewErrorAsync(applicationAreaType, new InternalError(400, TranslationKey.ErrorCsrf));
                }
            }

            return await next(context);
        }
    }

    public enum Csrf
    {
        Set,
        Check
    }
}
