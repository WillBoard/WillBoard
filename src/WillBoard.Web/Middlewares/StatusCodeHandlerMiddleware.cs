using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Errors;
using WillBoard.Web.Services;

namespace WillBoard.Web.Middlewares
{
    public class StatusCodeHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public StatusCodeHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            if (context.Response.HasStarted == true
                || context.Response.StatusCode < 400
                || context.Response.StatusCode >= 600
                || context.Response.ContentLength is not null
                || string.IsNullOrEmpty(context.Response.ContentType) == false)
            {
                return;
            }

            var errorService = context.RequestServices.GetRequiredService<ErrorService>();
            var result = await errorService.SystemPresentationViewErrorAsync(new ExternalError(context.Response.StatusCode, "", ""));
            await result.ExecuteAsync(context);
        }
    }
}
