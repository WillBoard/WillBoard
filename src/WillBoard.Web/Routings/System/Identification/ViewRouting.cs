using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.System.Identification
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/system/identification")
                .WithApplicationAreaType(ApplicationAreaType.SystemIdentification)
                .AddViewExceptionFilter();

            View.AuthenticationRouting.Register(routeGroup);
        }
    }
}
