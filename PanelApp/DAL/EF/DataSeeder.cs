using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.EF;

public class DataSeeder
{
    public static void Seed(PanelAppDbContext context)
    {
        FullName fullNameKa = new FullName
        {
            Id = 1,
            FirstName = "Ka",
            LastName = "Leung"
        };

        FullName fullNameSaid = new FullName
        {
            Id = 2,
            FirstName = "Said",
            LastName = "Khalaf"
        };

        FullName fullNameShaden = new FullName
        {
            Id = 3,
            FirstName = "Shaden",
            LastName = "Ng"
        };
        
        FullName fullNameMark = new FullName
        {
            Id = 4,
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

        Panel panel = new Panel
        {
            Id = 1,
            Name = "The Mental Condition",
            Size = 156,
            Logo = "./images/CodeStromLogo.png",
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
            AccessCode = new AccessCode(),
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
            AccessCode = new AccessCode()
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
            AccessCode = new AccessCode(),
        };

        /*
         * Database seeding
         */

        context.AdminPlatform.Add(adminPlatform);
        context.Organizations.Add(organization);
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
                    }
                },
                new Candidate
                {
                    Name = new FullName
                    {
                        FirstName = "Jane",
                        LastName = "Smith"
                    }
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
                    CandidateId = candidate1.Id,
                    PanelId = panel1.Id,
                    LotteryId = lottery1.Id,
                    Period = new Period
                    {
                        StartDate = DateTime.UtcNow, // ✅ FIXED
                        EndDate = DateTime.UtcNow.AddMonths(1) // ✅ FIXED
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
        
        //Panelquiz
        
        Suggestion panelAanraden = new Suggestion
        {
            Text = "We raden panels aan!"
        };
        Suggestion panelAfraden = new Suggestion
        {
            Text = "We raden panels niet aan!"
        };
        
        context.Suggestions.Add(panelAanraden);
        context.Suggestions.Add(panelAfraden);
        context.SaveChanges();

        Quiz panelQuiz = new Quiz
        {
            Id=1,
            Questions= new List<Question>(),
            TotalWeight = 0
        };
        panelQuiz.Suggestion = panelAanraden;
        context.Quizs.Add(panelQuiz);
        context.SaveChanges();
        
        Question question1 = new Question
        {
            Description = "Heeft u meer dan 6 maanden tijd voordat u uw feedback klaar wilt?",
            Answers = new List<QuestionAnswer>
            {
                new QuestionAnswer{Description = "Ja", Score = 3},
                new QuestionAnswer{Description = "Nee", Score = 0}
            },
            Weight = 10
        };
        question1.Quiz = panelQuiz;
        Question question2 = new Question
        {
            Description = "Heeft uw gemeente een openbare ruimte die minstens 100 mensen kan huizen voor de panel?",
            Answers = new List<QuestionAnswer>
            {
                new QuestionAnswer{Description = "Ja", Score = 3},
                new QuestionAnswer{Description = "Nee", Score = 0}
            },
            Weight = 10
        };
        question2.Quiz = panelQuiz;
        Question question3 = new Question
        {
            Description = "Vraag 3",
            Answers = new List<QuestionAnswer>
            {
                new QuestionAnswer{Description = "Optie 1", Score = 3},
                new QuestionAnswer{Description = "Optie 2", Score = 2},
                new QuestionAnswer{Description = "Optie 3", Score = 0}
            },
            Weight = 10
        };
        question3.Quiz = panelQuiz;
        
        context.Questions.Add(question1);
        context.Questions.Add(question2);
        context.Questions.Add(question3);
        context.SaveChanges();

    }
}