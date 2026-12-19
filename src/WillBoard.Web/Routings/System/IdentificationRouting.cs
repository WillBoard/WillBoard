using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.System
{
    public class IdentificationRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/system/identification");
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/system/identification");

            Routings.System.Identification.AuthenticationRouting.RegisterView(routeGroup);
        }
    }
}
