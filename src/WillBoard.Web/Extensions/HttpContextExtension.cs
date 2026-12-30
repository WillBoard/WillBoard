using Microsoft.AspNetCore.Http;
using WillBoard.Core.Enums;
using WillBoard.Web.Metadata;

namespace WillBoard.Web.Extensions
{
    public static class HttpContextExtension
    {
        public static ApplicationAreaType GetApplicationAreaType(this HttpContext httpContext)
        {
            var endpoint = httpContext.GetEndpoint();

            if (endpoint is null)
            {
                return ApplicationAreaType.None;
            }

            var applicationAreaTypeMetadata = endpoint.Metadata.GetMetadata<ApplicationAreaTypeMetadata>();

            if (applicationAreaTypeMetadata is null)
            {
                return ApplicationAreaType.None;
            }

            return applicationAreaTypeMetadata.ApplicationAreaType;
        }
    }
}
