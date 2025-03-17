using Microsoft.AspNetCore.Identity;

namespace PanelApp.UI.Web;

public class IdentitySeeder
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentitySeeder(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        //Creating Roles
        var userRole = new IdentityRole(CustomIdentityConstants.UserRole);
        _roleManager.CreateAsync(userRole).Wait();

        var adminRole = new IdentityRole(CustomIdentityConstants.AdminRole);
        _roleManager.CreateAsync(adminRole).Wait();
        
        var mark = new IdentityUser
        {
            Id = "markId",
            UserName = "shaden@kdg.be",
            Email = "shaden@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(mark, "Ng2004*").Wait();
    }
}