using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.EF;

public class DataSeeder
{
    public static void Seed(PanelAppDbContext context)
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
            Id = 1,
            Name = "The Mental Condition",
            Size = 156,
            Logo = "./images/CodeStromLogo.png",
            LotteryCategory = lotteryCategory,
            PanelManager = organization
        };
        
        PanelMember panelMember = new PanelMember()
        {
            Id = 1,
            FirstName = "Ka",
            LastName = "Leung",
            Gender = Gender.MALE,
            Email = "Ka.leung@kdg.be",
            DateOfBirth = new DateTime(2002,09,09),
            Municipality = "Antwerpen",
            Username = "Kaleung",
            Password = "Password123",
            AccessCode = new AccessCode(),
            Survey = new Survey()
        };
        
        /*
         * Database seeding
         */

        context.OrganizationAdmins.Add(organizationAdmin);
        context.Organizations.Add(organization);
        context.Panels.Add(panel);
        context.PanelMembers.Add(panelMember);
        
        context.SaveChanges();

        /*
         * 
         */
        
        
        if (!context.Candidates.Any())
        {
            context.Candidates.AddRange(
                new Candidate { Name = "John Doe" },
                new Candidate { Name = "Jane Smith" }
            );
        }

        if (!context.Panels.Any())
        {
            context.Panels.AddRange(
                new Panel { Name = "Panel 1" },
                new Panel { Name = "Panel 2" }
            );
        }

        if (!context.Lotteries.Any())
        {
            context.Lotteries.AddRange(
                new Lottery { Name = "Lottery 1" },
                new Lottery { Name = "Lottery 2" }
            );
        }

        context.SaveChanges();

        if (!context.Invitations.Any())
        {
            var candidate1 = context.Candidates.OrderBy(c => c.Id).First();
            var panel1 = context.Panels.OrderBy(p => p.Id).First();
            var lottery1 = context.Lotteries.OrderBy(l => l.Id).First();

            context.Invitations.AddRange(
                new Invitation
                {
                    CandidateId = candidate1.Id,
                    PanelId = panel1.Id,
                    LotteryId = lottery1.Id,
                    Period = new Period
                    {
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(1)
                    },
                    Status = Status.ACTIVE,
                    QrCode = new byte[0]
                },
                new Invitation
                {
                    CandidateId = candidate1.Id,
                    PanelId = panel1.Id,
                    LotteryId = lottery1.Id,
                    Period = new Period
                    {
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(1)
                    },
                    Status = Status.PENDING,
                    QrCode = new byte[0]
                }
            );
        }

        context.SaveChanges();
    }
}