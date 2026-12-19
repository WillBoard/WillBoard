using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.System
{
    public class AdministrationRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/system/administration");
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/system/administration");

            Routings.System.Administration.AccountRouting.RegisterView(routeGroup);
            Routings.System.Administration.BoardRouting.RegisterView(routeGroup);
            Routings.System.Administration.BanRouting.RegisterView(routeGroup);
            Routings.System.Administration.BanAppealRouting.RegisterView(routeGroup);
            Routings.System.Administration.ReportRouting.RegisterView(routeGroup);
            Routings.System.Administration.IpRouting.RegisterView(routeGroup);
            Routings.System.Administration.NavigationRouting.RegisterView(routeGroup);
            Routings.System.Administration.ConfigurationRouting.RegisterView(routeGroup);
            Routings.System.Administration.TranslationRouting.RegisterView(routeGroup);
            Routings.System.Administration.CacheRouting.RegisterView(routeGroup);
        }
    }
}
