using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Consts;
using WillBoard.Core.Errors;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Filters
{
    public sealed class ViewBoardFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var services = context.HttpContext.RequestServices;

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
                        CsrfService.Ensure(context.HttpContext);

                        return new RazorViewResult("/Views/Pages/Board/Presentation/AccessibilityPasswordPage.cshtml");
                    }
                default:
                    {
                        var errorService = services.GetRequiredService<ErrorService>();
                        return await errorService.SystemPresentationViewErrorAsync(new InternalError(404, TranslationKey.ErrorNotFound));
                    }
            }
        }
    }
}
