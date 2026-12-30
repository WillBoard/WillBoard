using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ApiCsrfFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var isValidated = await CsrfService.ValidateAsync(context.HttpContext);
            if (isValidated == false)
            {
                var applicationAreaType = context.HttpContext.GetApplicationAreaType();
                var errorService = context.HttpContext.RequestServices.GetRequiredService<ErrorService>();
                return await errorService.ApiErrorAsync(applicationAreaType, new InternalError(400, TranslationKey.ErrorCsrf));
            }

            return await next(context);
        }
    }
}
