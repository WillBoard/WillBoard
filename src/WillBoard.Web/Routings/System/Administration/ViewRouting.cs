using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/system/administration")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            View.AccountRouting.Register(routeGroup);
            View.BoardRouting.Register(routeGroup);
            View.BanRouting.Register(routeGroup);
            View.BanAppealRouting.Register(routeGroup);
            View.ReportRouting.Register(routeGroup);
            View.IpRouting.Register(routeGroup);
            View.NavigationRouting.Register(routeGroup);
            View.ConfigurationRouting.Register(routeGroup);
            View.TranslationRouting.Register(routeGroup);
            View.CacheRouting.Register(routeGroup);
        }
    }
}
