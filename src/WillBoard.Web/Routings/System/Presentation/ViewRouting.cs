using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.System.Presentation
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemPresentation)
                .AddViewExceptionFilter()
                .AddOnlineCounterFilter();

            View.MainRouting.Register(routeGroup);
        }
    }
}
