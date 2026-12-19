using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.Board
{
    public class InspectionRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/board/{boardId:boardId}/inspection");

            Routings.Board.Inspection.PostRouting.RegisterApi(routeGroup);
            Routings.Board.Inspection.SynchronizationRouting.RegisterApi(routeGroup);
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/board/{boardId:boardId}/inspection");

            Routings.Board.Inspection.MainRouting.RegisterView(routeGroup);
        }
    }
}
