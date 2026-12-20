using Microsoft.AspNetCore.Builder;
using WillBoard.Core.Enums;
using WillBoard.Web.Extensions;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class ApiRouting
    {
        public static void Register(WebApplication webApplication)
        {
            var routeGroup = webApplication
                .MapGroup("/api/{boardId:boardId}")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddApiExceptionFilter();

            Api.CaptchaRouting.Register(routeGroup);
            Api.VerificationRouting.Register(routeGroup);
            Api.PostRouting.Register(routeGroup);
            Api.ReportRouting.Register(routeGroup);
            Api.SynchronizationRouting.Register(routeGroup);
        }
    }
}
