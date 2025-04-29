using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PanelApp.BL.Domain.user;

namespace PanelApp.UI.Web.Identities;

public class MultiTenantSigninManager(
    UserManager<User> userManager,
    IHttpContextAccessor contextAccessor,
    IUserClaimsPrincipalFactory<User> claimsFactory,
    IOptions<IdentityOptions> optionsAccessor,
    ILogger<SignInManager<User>> logger,
    IAuthenticationSchemeProvider schemes,
    IUserConfirmation<User> confirmation,
    Tenant tenant
)
    : SignInManager<User>(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes,
        confirmation)
{
    public override Task<SignInResult> PasswordSignInAsync(User user, string password, bool isPersistent,
        bool lockoutOnFailure)
    {
        if (user.TenantId != tenant.Id)
        {
            return Task.FromResult(SignInResult.Failed);
        }

        return base.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure);
    }
};