using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PanelApp.BL.Domain.user;
using PanelApp.DAL.EF;

namespace PanelApp.UI.Web.Identities;

public class ApplicationUserStore(PanelAppDbContext context, Tenant tenant, IdentityErrorDescriber? describer = null)
    : UserStore<User>(context, describer)
{
    public override Task<IdentityResult> CreateAsync(User user,
        CancellationToken cancellationToken = new CancellationToken())
    {
        user.TenantId = tenant.Id;
        return base.CreateAsync(user, cancellationToken);
    }
};