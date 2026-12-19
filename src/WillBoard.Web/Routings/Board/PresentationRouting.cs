using Microsoft.AspNetCore.Builder;

namespace WillBoard.Web.Routings.Board
{
    public class PresentationRouting
    {
        public static void RegisterApi(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/{boardId:boardId}");

            Routings.Board.Presentation.CaptchaRouting.RegisterApi(routeGroup);
            Routings.Board.Presentation.VerificationRouting.RegisterApi(routeGroup);
            Routings.Board.Presentation.PostRouting.RegisterApi(routeGroup);
            Routings.Board.Presentation.ReportRouting.RegisterApi(routeGroup);
            Routings.Board.Presentation.SynchronizationRouting.RegisterApi(routeGroup);
        }

        public static void RegisterView(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/{boardId:boardId}");

            Routings.Board.Presentation.MainRouting.RegisterView(routeGroup);
            Routings.Board.Presentation.PostRouting.RegisterView(routeGroup);
            Routings.Board.Presentation.ReportRouting.RegisterView(routeGroup);
            Routings.Board.Presentation.BanRouting.RegisterView(routeGroup);
        }
    }
}
