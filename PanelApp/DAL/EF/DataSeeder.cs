using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.EF;

public class DataSeeder
{
    public static void Seed(PanelAppDbContext context)
    {
        FullName fullNameKa = new FullName
        {
            FirstName = "Ka",
            LastName = "Leung"
        };

        FullName fullNameSaid = new FullName
        {
            FirstName = "Said",
            LastName = "Khalaf"
        };

        FullName fullNameShaden = new FullName
        {
            FirstName = "Shaden",
            LastName = "Ng"
        };
        
        FullName fullNameMark = new FullName
        {
            FirstName = "Mark",
            LastName = "Ng"
        };
        
        Admin admin = new Admin
        {
            Id = 456,
            Password = "123456",
            Username = "mark@kdg.be",
            Name = fullNameMark,
            AdminPlatform = new AdminPlatform()
        };

        AdminPlatform adminPlatform = new AdminPlatform
        {
            // OrganizationAdminId = 1,
            Admins = new List<Admin>(),
            Organizations = new List<Organization>()
        };
        admin.AdminPlatform = adminPlatform;
        adminPlatform.Admins.Add(admin);

        Organization organization = new Organization
        {
            Id = 1,
            Username = "shaden@kdg.be",
            Password = "Delim9%",
            AdminPlatform = adminPlatform
        };
        adminPlatform.Organizations.Add(organization);

        LotteryCategory lotteryCategory = new LotteryCategory
        {
            Id = 1,
            Age = 5,
            Gender = Gender.MALE,
            Region = Region.BOOM,
            RequiredAnswer = "test"
        };

        var panels = new List<Panel>
        {
            new Panel
            {
                Name = "Duurzaamheid en Klimaat",
                Description = "Duurzaamheid draait om verantwoord omgaan met natuurlijke hulpbronnen om toekomstige generaties te ondersteunen. Klimaatverandering leidt tot extreme weersomstandigheden, maar door hernieuwbare energie en energiebesparing kunnen we de impact verminderen.",
                Size = 156,
                Logo = "citizenPanel2.png",
                LotteryCategory = lotteryCategory,
                PanelManager = organization
            },
            new Panel
            {
                Name = "Federale Partijfinanciering",
                Description = "Dit panel richt zich op het analyseren en verbeteren van de transparantie en eerlijkheid in de financiering van federale politieke partijen. Het doel is om concrete aanbevelingen te formuleren die bijdragen aan een eerlijk en transparant beleid.",
                Size = 100,
                Logo = "citizenPanel4.png",
                LotteryCategory = lotteryCategory,
                PanelManager = organization
            },
            new Panel
            {
                Name = "Toekomst van Mobiliteit",
                Description = "Dit panel onderzoekt innovatieve en duurzame manieren om mobiliteit in steden en dorpen te verbeteren. Ideeën zoals fietssnelwegen, deelmobiliteit en milieuvriendelijke vervoersopties komen aan bod.",
                Size = 120,
                Logo = "citizenPanel6.jpg",
                LotteryCategory = lotteryCategory,
                PanelManager = organization
            },
            new Panel
            {
                Name = "Sociale Inclusie en Gemeenschap",
                Description = "Het panel streeft naar meer sociale cohesie door barrières te identificeren en oplossingen te bieden voor inclusie van kwetsbare groepen binnen de gemeenschap.",
                Size = 90,
                Logo = "citizenPanel3.jpeg",
                LotteryCategory = lotteryCategory,
                PanelManager = organization
            },
            new Panel
            {
                Name = "Participatie bij Stedelijke Planning",
                Description = "Burgers worden uitgenodigd om deel te nemen aan de stedelijke planning van hun gemeente. Hier worden ideeën gedeeld over infrastructuur, mobiliteit en leefbaarheid.",
                Size = 150,
                Logo = "citizenPanel5.png",
                LotteryCategory = lotteryCategory,
                PanelManager = organization
            }
        };
        
        // Associate a variety of PanelPages for each Panel
        var informationTypes = new[] { InformationType.DOCUMENT, InformationType.IMAGE, InformationType.VIDEO, InformationType.TEXT, InformationType.DOCUMENT };
        for (int i = 0; i < panels.Count; i++)
        {
            InformationType type = informationTypes[i % informationTypes.Length];
            string content = type switch
            {
                InformationType.TEXT => $"Welkom bij het panel {panels[i].Name}. In deze sessie onderzoeken we belangrijke thema’s en vragen we je mening om samen aanbevelingen te formuleren.",
                InformationType.DOCUMENT => "https://example.com/docs/voorbeeld-document.pdf", // Replace with real link or public test doc
                InformationType.VIDEO => "https://www.youtube.com/embed/dQw4w9WgXcQ", // Embed link for testing
                InformationType.IMAGE => "/images/citizenPanel4.png",
                _ => "Geen informatie beschikbaar"
            };

            var panelPage = new PanelPage
            {
                Id = panels[i].Id,
                Title = $"Introductie voor {panels[i].Name}",
                Description = content,
                InformationType = type,
                Status = Status.ACTIVE,
                Recommendations = new List<Recommendation>(),
                Panel = panels[i]
            };

            context.PanelPages.Add(panelPage);
        }

        var panel = new Panel
        {
            Name = "Test Panel",
            Description = "Dit is een test panel.",
            Size = 10,
            Logo = "citizenPanel3.jpeg",
            LotteryCategory = lotteryCategory,
            PanelManager = organization
        };

        Candidate ka = new Candidate
        {
            Name = fullNameKa,
            Gender = Gender.MALE,
            Email = "ka@kdg.be",
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2002, 09, 09), DateTimeKind.Utc),
            Municipality = "Antwerpen",
            Username = "Kaleung",
            Password = "Password123",
            AccessCode = "FDSE6574",
        };
        
        Candidate said = new Candidate
        {
            Name = fullNameSaid,
            Gender = Gender.MALE,
            Email = "said@kdg.be",
            DateOfBirth =  DateTime.SpecifyKind(new DateTime(1997,06,21),DateTimeKind.Utc),
            Municipality = "Antwerpen",
            Username = "said",
            Password = "Password123",
            AccessCode = "CA885EF7"
        };
        
        Candidate shaden = new Candidate
        {
            Name = fullNameShaden,
            Gender = Gender.MALE,
            Email = "shaden@kdg.be",
            DateOfBirth =  DateTime.SpecifyKind(new DateTime(2001,04,05), DateTimeKind.Utc), 
            Municipality = "Berchem",
            Username = "shaden",
            Password = "Password123",
            AccessCode = "vCdE0923"
        };

        /*
         * Database seeding
         */

        context.AdminPlatform.Add(adminPlatform);
        context.Organizations.Add(organization);
        context.Panels.AddRange(panels);
        context.Panels.Add(panel);
        
                
        context.Candidates.Add(ka);
        context.Candidates.Add(said);
        context.Candidates.Add(shaden);
        
        context.SaveChanges();

        /*
         *
         */


        if (!context.Candidates.Any())
        {
            context.Candidates.AddRange(
                new Candidate
                {
                    Name = new FullName
                    {
                        FirstName = "John",
                        LastName = "Doe"
                    },
                    Gender = Gender.MALE
                },
                new Candidate
                {
                    Name = new FullName
                    {
                        FirstName = "Jane",
                        LastName = "Smith"
                    },
                    Gender = Gender.FEMALE
                }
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
                    Candidate = candidate1,
                    Panel = panel1,
                    // LotteryId = lottery1.Id,
                    Period = new Period
                    {
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(1)
                    },
                    Status = Status.ACTIVE,
                    QrCode = new byte[0],
                    SecurityCode = "123456AB"
                },
                new Invitation
                {
                    Candidate = candidate1,
                    Panel = panel1,
                    // LotteryId = lottery1.Id,
                    Period = new Period
                    {
                        StartDate = DateTime.UtcNow.AddMonths(-2),
                        EndDate = DateTime.UtcNow.AddMonths(-1)
                    },
                    Status = Status.PENDING,
                    QrCode = new byte[0],
                    SecurityCode = "12345678"
                }
            );
        }

        context.SaveChanges();
    }
}