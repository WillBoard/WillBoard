using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Consts;
using WillBoard.Core.Errors;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ApiBoardFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var services = context.HttpContext.RequestServices;
            var applicationAreaType = context.HttpContext.GetApplicationAreaType();

            var boardAccessService = services.GetRequiredService<BoardAccessService>();
            var boardAccess = await boardAccessService.CheckAsync(context.HttpContext);

            switch (boardAccess)
            {
                case BoardAccess.Granted:
                    {
                        return await next(context);
                    }

                case BoardAccess.PasswordRequired:
                    {
                        var errorService = services.GetRequiredService<ErrorService>();
                        return await errorService.ApiErrorAsync(applicationAreaType, new InternalError(403, TranslationKey.ErrorForbidden));
                    }

                default:
                    {
                        var errorService = services.GetRequiredService<ErrorService>();
                        return await errorService.ApiErrorAsync(applicationAreaType, new InternalError(404, TranslationKey.ErrorNotFound));
                    }
            }
        }
    }
}
