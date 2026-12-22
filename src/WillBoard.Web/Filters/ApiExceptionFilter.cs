using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ApiExceptionFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var httpContext = context.HttpContext;

            object result;

            try
            {
                result = await next(context);
            }
            catch (Exception exception)
            {
                if (context.HttpContext.Response.HasStarted == true)
                {
                    return TypedResults.Empty;
                }

                var logger = httpContext.RequestServices.GetRequiredService<ILogger<ApiExceptionFilter>>();
                logger.LogError(exception, "Exception occurred during request.");

                var applicationAreaType = httpContext.GetApplicationAreaType();
                var errorService = httpContext.RequestServices.GetRequiredService<ErrorService>();
                var errorResult = await errorService.ApiErrorAsync(applicationAreaType, exception.ToExternalError());
                return errorResult;
            }

            var response = httpContext.Response;

            if ((result is null || result is EmptyHttpResult)
                && response.StatusCode >= 400
                && response.HasStarted == false
                && string.IsNullOrEmpty(response.ContentType) == true)
            {
                var applicationAreaType = httpContext.GetApplicationAreaType();
                var errorService = httpContext.RequestServices.GetRequiredService<ErrorService>();
                return await errorService.ApiErrorAsync(applicationAreaType, new ExternalError(response.StatusCode, "", ""));
            }

            return result;
        }
    }
}
