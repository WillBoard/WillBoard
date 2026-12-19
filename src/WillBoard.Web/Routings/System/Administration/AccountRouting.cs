using System;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Application.Handlers.System.Administration.View.Commands.AcceptAccountInvitation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.ChangeAccountPassword;
using WillBoard.Application.Handlers.System.Administration.View.Commands.CreateAccount;
using WillBoard.Application.Handlers.System.Administration.View.Commands.DeactivateAccountAuthentication;
using WillBoard.Application.Handlers.System.Administration.View.Commands.RejectAccountInvitation;
using WillBoard.Application.Handlers.System.Administration.View.Commands.UpdateAccount;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccount;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountAuthentications;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountInvitations;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccounts;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetChangeAccountPassword;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateAccount;
using WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateAccount;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Managers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Filters;
using WillBoard.Web.Rendering;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.System.Administration
{
    public static class AccountRouting
    {
        public static void RegisterView(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("")
                .WithApplicationAreaType(ApplicationAreaType.SystemAdministration)
                .AddViewExceptionFilter()
                .AddViewAuthenticationFilter();

            routeGroup.MapGet("/accounts/{page:page=1}", async ([FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetAccountsQueryHandlerRequest()
                {
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountsPage.cshtml");
            })
            .WithName("System.Administration.View.Accounts")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/account/create", async ([FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetCreateAccountQueryHandlerRequest();

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountCreatePage.cshtml");
            })
            .WithName("System.Administration.View.AccountCreate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/account/create", async ([FromForm] CreateAccountCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Accounts");
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/account/{accountId:accountId}", async ([FromRoute] Guid accountId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetAccountQueryHandlerRequest()
                {
                    AccountId = accountId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountPage.cshtml");
            })
            .WithName("System.Administration.View.Account")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapGet("/account/{accountId:accountId}/update", async ([FromRoute] Guid accountId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetUpdateAccountQueryHandlerRequest()
                {
                    AccountId = accountId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountUpdatePage.cshtml");
            })
            .WithName("System.Administration.View.AccountUpdate")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/account/{accountId:accountId}/update", async ([FromRoute] Guid accountId, [FromForm] UpdateAccountCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (accountId != command.AccountId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.Account", new { accountId = accountId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/account/{accountId:accountId}/password/change", async ([FromRoute] Guid accountId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetChangeAccountPasswordQueryHandlerRequest()
                {
                    AccountId = accountId
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountPasswordChangePage.cshtml");
            })
            .WithName("System.Administration.View.AccountPasswordChange")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/account/{accountId:accountId}/password/change", async ([FromRoute] Guid accountId, [FromForm] ChangeAccountPasswordCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] AccountManager accountManager, HttpContext httpContext) =>
            {
                if (accountId != command.AccountId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                var account = accountManager.GetAccount();
                if (account.AccountId == accountId)
                {
                    httpContext.Response.Cookies.Delete("authentication");
                }

                return Results.RedirectToRoute("System.Administration.View.Account", new { accountId = accountId });
            })
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/account/{accountId:accountId}/authentications/{page:page=1}", async ([FromRoute] Guid accountId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetAccountAuthenticationsQueryHandlerRequest()
                {
                    AccountId = accountId,
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountAuthenticationsPage.cshtml");
            })
            .WithName("System.Administration.View.AccountAuthentications")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/account/{accountId:accountId}/authentication/{authenticationId:authenticationId}/deactivate", async ([FromRoute] Guid accountId, [FromRoute] Guid authenticationId, [FromForm] DeactivateAccountAuthenticationCommandHandlerRequest command, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                if (accountId != command.AccountId || authenticationId != command.AuthenticationId)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(new InternalError(400, TranslationKey.ErrorBadRequest));
                }

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.AccountAuthentications", new { AccountId = accountId });
            })
            .WithName("System.Administration.View.AccountAuthenticationDeactivate")
            .AddViewCsrfFilter(Csrf.Check)
            .DisableAntiforgery();

            routeGroup.MapGet("/account/{accountId:accountId}/invitations/{page:page=1}", async ([FromRoute] Guid accountId, [FromRoute] int page, [FromServices] IMediator mediator, [FromServices] ErrorService errorService, [FromServices] ViewModelManager viewModelManager) =>
            {
                var query = new GetAccountInvitationsQueryHandlerRequest()
                {
                    AccountId = accountId,
                    Page = page
                };

                var result = await mediator.Send(query);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                viewModelManager.SetPageViewModel(result.Value.PageViewModel);

                return new RazorViewResult("/Views/Pages/System/Administration/AccountInvitationsPage.cshtml");
            })
            .WithName("System.Administration.View.AccountInvitations")
            .AddViewCsrfFilter(Csrf.Set);

            routeGroup.MapPost("/account/{accountId:accountId}/invitation/{invitationId:invitationId}/accept", async ([FromRoute] Guid accountId, [FromRoute] Guid invitationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var command = new AcceptAccountInvitationCommandHandlerRequest()
                {
                    AccountId = accountId,
                    InvitationId = invitationId
                };

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.AccountInvitations", new { AccountId = accountId });
            })
            .WithName("System.Administration.View.AccountInvitationAccept")
            .AddViewCsrfFilter(Csrf.Check);

            routeGroup.MapPost("/account/{accountId:accountId}/invitation/{invitationId:invitationId}/reject", async ([FromRoute] Guid accountId, [FromRoute] Guid invitationId, [FromServices] IMediator mediator, [FromServices] ErrorService errorService) =>
            {
                var command = new RejectAccountInvitationCommandHandlerRequest()
                {
                    AccountId = accountId,
                    InvitationId = invitationId
                };

                var result = await mediator.Send(command);

                if (!result.Success)
                {
                    return await errorService.SystemAdministrationViewErrorAsync(result.Error);
                }

                return Results.RedirectToRoute("System.Administration.View.AccountInvitations", new { AccountId = accountId });
            })
            .WithName("System.Administration.View.AccountInvitationReject")
            .AddViewCsrfFilter(Csrf.Check);
        }
    }
}
