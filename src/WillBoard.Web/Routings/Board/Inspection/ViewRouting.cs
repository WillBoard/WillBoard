using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.Board.Inspection
{
    public static class ViewRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/board/{boardId:boardId}/inspection")
                .WithApplicationAreaType(ApplicationAreaType.BoardInspection)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            View.MainRouting.Register(routeGroup);
        }
    }
}
