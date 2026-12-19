using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using WillBoard.Core.Enums;
using WillBoard.Web.Filters;
using WillBoard.Web.Metadata;

namespace WillBoard.Web.Extensions
{
    public static class EndpointConventionBuilderExtension
    {
        public static TBuilder WithApplicationAreaType<TBuilder>(this TBuilder builder, ApplicationAreaType applicationAreaType) where TBuilder : IEndpointConventionBuilder
        {
            return builder.WithMetadata(new ApplicationAreaTypeMetadata(applicationAreaType));
        }

        public static TBuilder AddApiExceptionFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ApiExceptionFilter());
        }

        public static TBuilder AddViewExceptionFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ViewExceptionFilter());
        }

        public static TBuilder AddApiAuthenticationFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ApiAuthenticationFilter());
        }

        public static TBuilder AddViewAuthenticationFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ViewAuthenticationFilter());
        }

        public static TBuilder AddApiBoardFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ApiBoardFilter());
        }

        public static TBuilder AddViewBoardFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ViewBoardFilter());
        }

        public static TBuilder AddApiCsrfFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ApiCsrfFilter());
        }

        public static TBuilder AddViewCsrfFilter<TBuilder>(this TBuilder builder, Csrf csrf) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new ViewCsrfFilter(csrf));
        }

        public static TBuilder AddOnlineCounterFilter<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
        {
            return builder.AddEndpointFilter(new OnlineCounterFilter());
        }
    }
}
