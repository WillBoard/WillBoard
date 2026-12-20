using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.Board.Administration
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/board/{boardId:boardId}/administration")
                .WithApplicationAreaType(ApplicationAreaType.BoardAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            View.BoardRouting.Register(routeGroup);
            View.BanRouting.Register(routeGroup);
            View.BanAppealRouting.Register(routeGroup);
            View.ReportRouting.Register(routeGroup);
            View.InvitationRouting.Register(routeGroup);
            View.AuthorizationRouting.Register(routeGroup);
            View.PostRouting.Register(routeGroup);
            View.ThreadRouting.Register(routeGroup);
            View.IpRouting.Register(routeGroup);
        }
    }
}
