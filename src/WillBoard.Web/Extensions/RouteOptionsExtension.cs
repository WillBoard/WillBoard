using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Constraints;

namespace WillBoard.Web.Extensions
{
    public static class RouteOptionsExtension
    {
        public static RouteOptions AddRouteConstraints(this RouteOptions options)
        {
            options.SetParameterPolicy<BoardIdRouteConstraint>("boardId");
            options.SetParameterPolicy<IntRouteConstraint>("postId");
            options.SetParameterPolicy<IntRouteConstraint>("threadId");
            options.SetParameterPolicy<IntRouteConstraint>("last");
            options.SetParameterPolicy<IntRouteConstraint>("page");
            options.SetParameterPolicy<BoolRouteConstraint>("thread");
            options.SetParameterPolicy<IntRouteConstraint>("ipVersion");
            options.SetParameterPolicy<IpNumberRouteConstraint>("ipNumber");
            options.SetParameterPolicy<GuidRouteConstraint>("accountId");
            options.SetParameterPolicy<GuidRouteConstraint>("authenticationId");
            options.SetParameterPolicy<GuidRouteConstraint>("authorizationId");
            options.SetParameterPolicy<GuidRouteConstraint>("invitationId");
            options.SetParameterPolicy<GuidRouteConstraint>("banId");
            options.SetParameterPolicy<GuidRouteConstraint>("banAppealId");
            options.SetParameterPolicy<GuidRouteConstraint>("reportId");
            options.SetParameterPolicy<GuidRouteConstraint>("navigationId");
            options.SetParameterPolicy<ConfigurationKeyRouteConstraint>("configurationKey");
            options.SetParameterPolicy<TranslationLanguageRouteConstraint>("translationLanguage");
            options.SetParameterPolicy<TranslationKeyRouteConstraint>("translationKey");

            return options;
        }

        private sealed class BoardIdRouteConstraint : RegexRouteConstraint
        {
            public BoardIdRouteConstraint() : base("^[a-z0-9]{1,32}$")
            {
            }
        }

        private sealed class IpNumberRouteConstraint : RegexRouteConstraint
        {
            public IpNumberRouteConstraint() : base("^[1-9]+[0-9]{0,38}$")
            {
            }
        }

        private sealed class ConfigurationKeyRouteConstraint : RegexRouteConstraint
        {
            public ConfigurationKeyRouteConstraint() : base("^[a-z0-9]{1,128}$")
            {
            }
        }

        private sealed class TranslationLanguageRouteConstraint : RegexRouteConstraint
        {
            public TranslationLanguageRouteConstraint() : base("^[a-z0-9]{1,32}$")
            {
            }
        }

        private sealed class TranslationKeyRouteConstraint : RegexRouteConstraint
        {
            public TranslationKeyRouteConstraint() : base("^[a-z0-9]{1,128}$")
            {
            }
        }
    }
}
