using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/{boardId:boardId}")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddViewExceptionFilter();

            View.MainRouting.Register(routeGroup);
            View.PostRouting.Register(routeGroup);
            View.ReportRouting.Register(routeGroup);
            View.BanRouting.Register(routeGroup);
        }
    }
}
