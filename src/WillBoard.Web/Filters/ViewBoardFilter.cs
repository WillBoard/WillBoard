using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Constants;
using WillBoard.Core.Errors;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ViewBoardFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var serviceProvider = context.HttpContext.RequestServices;

            var boardAccessService = serviceProvider.GetRequiredService<BoardAccessService>();
            var boardAccess = await boardAccessService.CheckAsync(context.HttpContext);

            switch (boardAccess)
            {
                case BoardAccess.Granted:
                    {
                        return await next(context);
                    }
                case BoardAccess.PasswordRequired:
                    {
                        CsrfService.Ensure(context.HttpContext);

                        return new RazorViewResult("/Views/Pages/Board/Presentation/AccessibilityPasswordPage.cshtml");
                    }
                default:
                    {
                        var errorService = serviceProvider.GetRequiredService<ErrorService>();
                        return await errorService.SystemPresentationViewErrorAsync(new InternalError(404, TranslationKey.ErrorNotFound));
                    }
            }
        }
    }
}
