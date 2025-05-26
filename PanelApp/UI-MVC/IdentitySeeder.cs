using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.User;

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
        
        var organizationRole = new IdentityRole(CustomIdentityConstants.OrganizationRole);
        _roleManager.CreateAsync(organizationRole).Wait();
        
        var panelMember = new IdentityRole(CustomIdentityConstants.PanelMemberRole);
        _roleManager.CreateAsync(panelMember).Wait();
        var mark = new IdentityUser
        {
            Id = "shadenId",
            UserName = "shaden@kdg.be",
            Email = "shaden@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(mark, "Password123*").Wait();
        await _userManager.AddToRoleAsync(mark, CustomIdentityConstants.AdminRole);
        
        var adminKa = new IdentityUser
        {
            Id = "adminKaId",
            UserName = "ka@kdg.be",
            Email = "ka@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(adminKa, "Password123*").Wait();
        await _userManager.AddToRoleAsync(adminKa, CustomIdentityConstants.AdminRole);
        
        var organizationKa = new IdentityUser
        {
            Id = "organizationKaId",
            UserName = "leung@kdg.be",
            Email = "leung@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(organizationKa, "Password1*").Wait();
        await _userManager.AddToRoleAsync(organizationKa, CustomIdentityConstants.OrganizationRole);

        var organizationSa = new IdentityUser
        {
            Id = "organizationSaId",
            UserName = "saidOrganization@kdg.be",
            Email = "saidOrganization@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(organizationSa, "Password1*").Wait();
        await _userManager.AddToRoleAsync(organizationSa, CustomIdentityConstants.OrganizationRole);
        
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
        await _userManager.AddToRoleAsync(jori, CustomIdentityConstants.PanelMemberRole);
        
        var anas = new IdentityUser
        {
            Id = "anasId",
            UserName = "anas@kdg.be",
            Email = "anas@kdg.be",
            EmailConfirmed = true
        };
        _userManager.CreateAsync(anas, "Password123*").Wait();
        await _userManager.AddToRoleAsync(anas, CustomIdentityConstants.UserRole);
        
        var markAdmin = new IdentityUser
        {
            Id = "markId",
            Email = "mark@kdg.be",
            UserName = "mark@kdg.be",
            EmailConfirmed = true,
        };
        _userManager.CreateAsync(markAdmin, "Password123*").Wait();
        await _userManager.AddToRoleAsync(markAdmin, CustomIdentityConstants.OrganizationRole);
    }
    
    // private async Task AddAdminToTable(IdentityUser identityUser)
    // {
    //     if (await _userManager.IsInRoleAsync(identityUser, CustomIdentityConstants.AdminRole))
    //     {
    //         var admin = new Admin
    //         {
    //             Id = identityUser.Id, // Assuming Admin has UserId as IdentityUser Id
    //             Username = identityUser.UserName,
    //             Password = 
    //             // Add other properties for Admin if needed
    //         };
    //
    //         _context.Admins.Add(admin);
    //         await _context.SaveChangesAsync();
    //     }
    // }
}