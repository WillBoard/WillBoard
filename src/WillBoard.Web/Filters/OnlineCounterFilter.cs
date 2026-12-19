using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;

namespace WillBoard.Web.Filters
{
    public sealed class OnlineCounterFilter : IEndpointFilter
    {
        public async ValueTask<object> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var services = context.HttpContext.RequestServices;
            var ipManager = services.GetRequiredService<IpManager>();

            var counterService = services.GetRequiredService<IOnlineCounterService>();
            counterService.AddOrUpdate(ipManager.GetIpVersion(), ipManager.GetIpNumber());

            return await next(context);
        }
    }
}
