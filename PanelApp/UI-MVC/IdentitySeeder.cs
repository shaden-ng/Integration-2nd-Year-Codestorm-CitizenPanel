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
        await _userManager.AddToRoleAsync(mark, CustomIdentityConstants.UserRole);
        
        var ka = new IdentityUser
        {
            Id = "kaId",
            UserName = "ka@kdg.be",
            Email = "ka@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(ka, "Password123*").Wait();
        await _userManager.AddToRoleAsync(ka, CustomIdentityConstants.AdminRole);

        var said = new IdentityUser
        {
            Id = "saidId",
            UserName = "said@kdg.be",
            Email = "said@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(said, "Password123*").Wait();
        await _userManager.AddToRoleAsync(said, CustomIdentityConstants.UserRole);

        var jori = new IdentityUser
        {
            Id = "joriId",
            UserName = "jori@kdg.be",
            Email = "jori@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(jori, "Password123*").Wait();
        await _userManager.AddToRoleAsync(jori, CustomIdentityConstants.UserRole);
        
        var anas = new IdentityUser
        {
            Id = "anasId",
            UserName = "anas@kdg.be",
            Email = "anas@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(anas, "Password123*").Wait();
        await _userManager.AddToRoleAsync(anas, CustomIdentityConstants.UserRole);
    }
}