using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Identification.View.Commands.SignIn;
using WillBoard.Application.Handlers.System.Identification.View.Commands.SignOut;
using WillBoard.Application.Handlers.System.Identification.View.Queries.GetSignIn;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Identification
{
    public static class AuthenticationRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemIdentification)
                .AddViewExceptionFilter();

            routeGroup.MapGet("/sign-in", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var query = new GetSignInQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemIdentificationViewErrorAsync(result.Error);
                }

                return new RazorViewResult("/Views/Pages/System/Identification/SignInPage.cshtml");
            })
            .WithName("System.Identification.View.SignIn")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/sign-in", async ([FromForm] SignInCommandHandlerRequest command, [FromServices] IConfigurationService configurationService, [FromServices] IAuthenticationTokenService authenticationTokenService, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                var userAgentHeader = httpContext.Request.Headers["User-Agent"].ToString();
                command.Name = userAgentHeader.Substring(0, Math.Min(userAgentHeader.Length, 256));

                if (configurationService.Configuration.Administration.VerificationType == VerificationType.ReCaptcha)
                {
                    command.VerificationValue = httpContext.Request.Form["g-recaptcha-response"].ToString();
                }
                else if (configurationService.Configuration.Administration.VerificationType == VerificationType.Turnstile)
                {
                    command.VerificationValue = httpContext.Request.Form["cf-turnstile-response"].ToString();
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemIdentificationViewErrorAsync(result.Error);
                }

                CookieOptions cookieOptions = new CookieOptions
                {
                    Expires = result.Value.DataModel.Expiration,
                    HttpOnly = true,
                    IsEssential = true
                };

                httpContext.Response.Cookies.Append("authentication", authenticationTokenService.Encode(result.Value.DataModel.AccountId, result.Value.DataModel.AuthenticationId), cookieOptions);

                return Results.RedirectToRoute("System.Administration.View.Account", new { accountId = result.Value.DataModel.AccountId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapPost("/sign-out", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, HttpContext httpContext) =>
            {
                var command = new SignOutCommandHandlerRequest();

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemIdentificationViewErrorAsync(result.Error);
                }

                httpContext.Response.Cookies.Delete("authentication");

                return Results.RedirectToRoute("System.Identification.View.SignIn");
            })
            .WithName("System.Identification.View.SignOut")
            .AddViewAuthenticationFilter()
            .AddViewCsrfFilter(Csrf.Check);
        }
    }
}
