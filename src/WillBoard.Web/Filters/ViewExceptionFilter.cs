using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ViewExceptionFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var httpContext = context.HttpContext;

            try
            {
                return await next(context);
            }
            catch (Exception exception)
            {
                if (context.HttpContext.Response.HasStarted == true)
                {
                    return TypedResults.Empty;
                }

                var logger = httpContext.RequestServices.GetRequiredService<ILogger<ViewExceptionFilter>>();
                logger.LogError(exception, "Exception occurred during request.");

                var applicationAreaType = httpContext.GetApplicationAreaType();
                var errorService = httpContext.RequestServices.GetRequiredService<ErrorService>();
                var result = await errorService.ViewErrorAsync(applicationAreaType, exception.ToExternalError());
                return result;
            }
        }
    }
}
