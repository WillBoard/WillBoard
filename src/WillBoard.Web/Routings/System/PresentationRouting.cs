using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.System
{
    public class PresentationRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api");
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("");

            Routings.System.Presentation.MainRouting.RegisterView(routeGroup);
        }
    }
}
