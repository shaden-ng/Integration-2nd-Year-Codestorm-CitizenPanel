using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.EF;

public class DataSeeder
{
    public static void Seed(PanelAppDbContext panelAppDbContext)
    {
        Admin admin = new Admin
        {
            Id = 456,
            Password = "123456",
            Username = "mark@kdg.be",
            OrganizationAdmin = new OrganizationAdmin()
        };
        
        OrganizationAdmin organizationAdmin = new OrganizationAdmin
        {
            OrganizationAdminId = 1,
            Admins = new List<Admin>(), 
            Organizations = new List<Organization>()
        };
        admin.OrganizationAdmin = organizationAdmin;
        organizationAdmin.Admins.Add(admin);
        
        Organization organization = new Organization
        {
            Id = 1,
            Username = "shaden@kdg.be",
            Password = "Delim9%",
            OrganizationAdmin = organizationAdmin
        };
        organizationAdmin.Organizations.Add(organization);

        LotteryCategory lotteryCategory = new LotteryCategory
        {
            Id = 1,
            Age = 5,
            Gender = Gender.MALE,
            Region = Region.BOOM,
            RequiredAnswer = "test"
        };
        
        Panel panel = new Panel
        {
            Id = 1 ,
            Name = "The Mental Condition",
            Size = 156,
            Logo = "./images/CodeStromLogo.png",
            LotteryCategory = lotteryCategory,
            PanelManager = organization
        };
        
        /*
         * Database seeding
         */
        
        panelAppDbContext.OrganizationAdmins.Add(organizationAdmin);
        panelAppDbContext.Organizations.Add(organization);
        panelAppDbContext.Panels.Add(panel);

        panelAppDbContext.SaveChanges();
    }
}