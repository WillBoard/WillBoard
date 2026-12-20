using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.Board.Inspection
{
    public static class ApiRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/board/{boardId:boardId}/inspection")
                .WithApplicationAreaType(ApplicationAreaType.BoardInspection)
                .AddApiExceptionFilter()
                .AddApiAuthenticationFilter();

            Api.PostRouting.Register(routeGroup);
            Api.SynchronizationRouting.Register(routeGroup);
        }
    }
}
