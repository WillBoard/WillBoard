using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ILogger<ExceptionHandlerMiddleware> logger)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Exception occurred during request.");

                if (context.Response.HasStarted == true)
                {
                    return;
                }

                var errorService = context.RequestServices.GetRequiredService<ErrorService>();
                var result = await errorService.SystemPresentationViewErrorAsync(exception.ToExternalError());
                await result.ExecuteAsync(context);
            }
        }
    }
}
