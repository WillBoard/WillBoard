using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.Board
{
    public class AdministrationRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/board/{boardId:boardId}/administration");
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/board/{boardId:boardId}/administration");

            Routings.Board.Administration.BoardRouting.RegisterView(routeGroup);
            Routings.Board.Administration.BanRouting.RegisterView(routeGroup);
            Routings.Board.Administration.BanAppealRouting.RegisterView(routeGroup);
            Routings.Board.Administration.ReportRouting.RegisterView(routeGroup);
            Routings.Board.Administration.InvitationRouting.RegisterView(routeGroup);
            Routings.Board.Administration.AuthorizationRouting.RegisterView(routeGroup);
            Routings.Board.Administration.PostRouting.RegisterView(routeGroup);
            Routings.Board.Administration.ThreadRouting.RegisterView(routeGroup);
            Routings.Board.Administration.IpRouting.RegisterView(routeGroup);
        }
    }
}
