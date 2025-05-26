using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.EF;

public class DataSeeder
{
    public static void Seed(PanelAppDbContext context)
    {
        // Check if HomePageContent already exists
        if (!context.HomePageContents.Any())
        {
            var homePageContents = new List<HomePageContent>
            {
                new HomePageContent
                {
                    SectionKey = "WelkomBijHetBurgerpanelPlatform",
                    SectionTitle = "Welkom bij het Burgerpanel Platform",
                    SectionContent = "Content"
                },
                new HomePageContent
                {
                    SectionKey = "WhatIsCitizenPanel",
                    SectionTitle = "Wat is een burgerpanel?",
                    SectionContent =
                        "Een burgerpanel is een groep burgers die samenkomt om mee te denken, advies te geven of beslissingen te beïnvloeden over maatschappelijke thema's. Deelnemers worden geselecteerd op basis van diverse criteria om een representatief beeld van de samenleving te vormen. Via bijeenkomsten, enquêtes of online discussies delen zij hun mening en ervaringen, waarmee beleidsmakers en organisaties beter onderbouwde keuzes kunnen maken."
                },
                new HomePageContent
                {
                    SectionKey = "ParticipateNow",
                    SectionTitle = "Doe nu mee!",
                    SectionContent =
                        "Wil jij invloed uitoefenen op belangrijke maatschappelijke thema's? Meld je aan voor ons burgerpanel en deel jouw mening! Om te kijken of het panel bij jou past, vragen we je om een korte test te doen. Dit duurt slechts een paar minuten en helpt ons om een diverse groep deelnemers samen te stellen. Klik hieronder om de test te starten en ontdek hoe jij kunt bijdragen!"
                }
            };

            context.HomePageContents.AddRange(homePageContents);
            context.SaveChanges();
            Console.WriteLine("✅ HomePageContent saved.");
        }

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
            Password = "123456",
            Username = "mark@kdg.be",
            Name = fullNameMark,
            AdminPlatform = new AdminPlatform()
        };

        AdminPlatform adminPlatform = new AdminPlatform
        {
            Admins = new List<Admin>(),
            Organizations = new List<Organization>()
        };
        context.AdminPlatform.Add(adminPlatform);
        context.SaveChanges();
        admin.AdminPlatform = adminPlatform;
        adminPlatform.Admins.Add(admin);

        Organization markOrganization = new Organization
        {
            Username = "mark@kdg.be",
            Password = "Password123*",
            OrganizationName = "CodeStorm",
            AdminPlatform = adminPlatform
        };

        Organization saidOrganization = new Organization
        {
            Username = "saidOrganization@kdg.be",
            Password = "Password123*",
            AdminPlatform = adminPlatform
        };
        Organization kaOrganization = new Organization
        {
            Username = "leung@kdg.be",
            Password = "Password123*",
            AdminPlatform = adminPlatform
        };
        context.Organizations.Add(markOrganization);
        context.Organizations.Add(saidOrganization);
        context.Organizations.Add(kaOrganization);
        context.SaveChanges();
        adminPlatform.Organizations.Add(markOrganization);
        adminPlatform.Organizations.Add(saidOrganization);

        LotteryCategory lotteryCategory = new LotteryCategory
        {
            Age = 5,
            Gender = Gender.MALE,
            Region = Region.BOOM,
            RequiredAnswer = "test"
        };

        // 1. Create and save Panels
        var panels = new List<Panel>
        {
            new Panel
            {
                Name = "Duurzaamheid en Klimaat",
                Description = "Duurzaamheid draait om verantwoord omgaan met natuurlijke hulpbronnen...",
                Size = 156,
                Logo = "/images/citizenPanel2.png",
                LotteryCategory = lotteryCategory,
                PanelManager = kaOrganization,
                PanelCriteria = new PanelCriteria()
            },
            new Panel
            {
                Name = "Federale Partijfinanciering",
                Description = "Dit panel richt zich op het analyseren en verbeteren...",
                Size = 100,
                Logo = "/images/citizenPanel4.png",
                LotteryCategory = lotteryCategory,
                PanelManager = kaOrganization
            },
            new Panel
            {
                Name = "Toekomst van Mobiliteit",
                Description = "Dit panel onderzoekt innovatieve en duurzame manieren...",
                Size = 120,
                Logo = "/images/citizenPanel6.jpg",
                LotteryCategory = lotteryCategory,
                PanelManager = kaOrganization,
                PanelCriteria = new PanelCriteria()
            },
            new Panel
            {
                Name = "Sociale Inclusie en Gemeenschap",
                Description = "Het panel streeft naar meer sociale cohesie...",
                Size = 90,
                Logo = "/images/citizenPanel3.jpeg",
                LotteryCategory = lotteryCategory,
                PanelManager = saidOrganization,
                PanelCriteria = new PanelCriteria()
            },
            new Panel
            {
                Name = "Participatie bij Stedelijke Planning",
                Description = "Burgers worden uitgenodigd om deel te nemen aan stedelijke planning...",
                Size = 150,
                Logo = "/images/citizenPanel5.png",
                LotteryCategory = lotteryCategory,
                PanelManager = saidOrganization,
                PanelCriteria = new PanelCriteria
                {
                    Criterias = new List<Criteria>
                    {
                        new Criteria
                        {
                            CriteriaDescription = "VERVOER",
                            AskCandidate = true,
                            CitizenCharacteristic = new List<CitizenCharacteristic>
                            {
                                new CitizenCharacteristic
                                {
                                    CharacteristicKey = "VERVOER",
                                    CharacteristicValue = "AUTO"
                                },
                                new CitizenCharacteristic
                                {
                                    CharacteristicKey = "VERVOER",
                                    CharacteristicValue = "FIETS"
                                }
                            }
                        },
                        new Criteria
                        {
                            CriteriaDescription = "HOBBY",
                            AskCandidate = false,
                            CitizenCharacteristic = new List<CitizenCharacteristic>
                            {
                                new CitizenCharacteristic
                                {
                                    CharacteristicKey = "HOBBY",
                                    CharacteristicValue = "BASKETBAL"
                                },
                                new CitizenCharacteristic
                                {
                                    CharacteristicKey = "HOBBY",
                                    CharacteristicValue = "VOETBAL"
                                }
                            }
                        }
                    }
                }
            }
        };

        context.Panels.AddRange(panels);

        context.SaveChanges(); // ✅ Save to get IDs
        Console.WriteLine("✅ Panels saved.");

        //Creating & saving a meeting
        Meeting meeting1 = new Meeting
        {
            Panel = panels[0]
        };
        context.Meetings.Add(meeting1);
        context.SaveChanges();

        Panel panel = new Panel
        {
            Name = "Test Panel",
            Description = "Dit is een test panel.",
            Size = 10,
            Logo = "/images/citizenPanel3.jpeg",
            LotteryCategory = lotteryCategory,
            PanelManager = saidOrganization,
            PanelCriteria = new PanelCriteria()
        };

        Recommendation recommendation1 = new Recommendation
        {
            Title = "Aanbeveling voor duurzame energie",
            Description = "We bevelen aan om meer te investeren in zonne-energieprojecten in de gemeente.",
            Status = Status.ACTIVE,
            SelectedVoteOptionType = VoteOptionType.OPINION,
            Period = new Period
            {
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(7)
            },
            VoteOptions = new List<VoteOption>
            {
                new VoteOption
                {
                    VoteOptionType = VoteOptionType.OPINION,
                    AgreeCount = 0,
                    DisagreeCount = 0,
                    NeutralCount = 0
                }
            }
        };

        context.Recommendations.Add(recommendation1);
        context.SaveChanges();

        var informationTypes = new[]
        {
            InformationType.DOCUMENT, InformationType.IMAGE,
            InformationType.VIDEO, InformationType.TEXT, InformationType.DOCUMENT
        };

        var panelPages = new List<PanelPage>();
        for (int i = 0; i < panels.Count; i++)
        {
            InformationType type = informationTypes[i % informationTypes.Length];
            string content = type switch
            {
                InformationType.TEXT => $"Welkom bij het panel {panels[i].Name}. In deze sessie...",
                InformationType.DOCUMENT => "https://example.com/docs/voorbeeld-document.pdf",
                InformationType.VIDEO => "https://www.youtube.com/embed/dQw4w9WgXcQ",
                InformationType.IMAGE => "/images/citizenPanel4.png",
                _ => "Geen informatie beschikbaar"
            };

            var panelPage = new PanelPage
            {
                InformationType = type,
                Status = Status.ACTIVE,
                Recommendations = new List<Recommendation>(),
                Panel = panels[i]
            };

            panelPages.Add(panelPage);
        }

        panelPages[0].Recommendations.Add(recommendation1);

        context.PanelPages.AddRange(panelPages);
        context.SaveChanges(); // ✅ Save to get PanelPage IDs
        Console.WriteLine("✅ PanelPages saved.");

        // 3. Create and save Posts linked to PanelPages
        foreach (var panelPage in panelPages)
        {
            var posts = new List<Post>
            {
                new Post
                {
                    Title = "Kick-off bijeenkomst succesvol verlopen",
                    Content =
                        "Afgelopen dinsdag vond onze eerste bijeenkomst plaats. We hebben kennisgemaakt en de belangrijkste thema's besproken. De energie in de groep was fantastisch!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Belangrijke documenten beschikbaar",
                    Content =
                        "Alle deelnemers kunnen nu de achtergronddocumenten downloaden via de panelpagina. Neem deze zeker door voor onze volgende sessie.",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Tussenstand: eerste aanbevelingen",
                    Content =
                        "We hebben de eerste concept-aanbevelingen geformuleerd. Deze worden momenteel intern besproken en binnenkort met jullie gedeeld.",
                    IsPublic = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Inspirerende gastspreker bevestigd",
                    Content = "Voor onze volgende sessie hebben we een expert op het gebied van " +
                              panelPage.Panel.Name.Split(' ').First() + " uitgenodigd. Meer details volgen snel!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-14),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Terugblik vorige sessie",
                    Content =
                        "In onze laatste bijeenkomst hebben we vooral gefocust op praktische oplossingen. Er kwamen veel creatieve ideeën naar voren!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-21),
                    PanelPageId = panelPage.Id
                }
            };

            // Add panel-specific posts
            switch (panelPage.Panel.Name)
            {
                case "Duurzaamheid en Klimaat":
                    posts.Add(new Post
                    {
                        Title = "Excursie naar duurzaam bedrijf",
                        Content =
                            "We organiseren een bezoek aan een lokaal bedrijf dat vooroploopt in circulaire economie. Interesse? Meld je aan via de link in je mailbox.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        PanelPageId = panelPage.Id
                    });
                    break;

                case "Federale Partijfinanciering":
                    posts.Add(new Post
                    {
                        Title = "Nieuwe cijfers beschikbaar",
                        Content =
                            "De meest recente financiële overzichten van politieke partijen zijn toegevoegd aan onze documentenbank.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        PanelPageId = panelPage.Id
                    });
                    break;

                case "Toekomst van Mobiliteit":
                    posts.Add(new Post
                    {
                        Title = "Verkeersmetingen in uw buurt",
                        Content =
                            "De eerste resultaten van onze verkeerstellingen zijn binnen. Deze vormen belangrijke input voor onze aanbevelingen.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-4),
                        PanelPageId = panelPage.Id
                    });
                    break;

                case "Sociale Inclusie en Gemeenschap":
                    posts.Add(new Post
                    {
                        Title = "Community activiteit gepland",
                        Content =
                            "We organiseren een buurtbijeenkomst om meer input te verzamelen. Alle panelleden zijn van harte welkom!",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        PanelPageId = panelPage.Id
                    });
                    break;

                case "Participatie bij Stedelijke Planning":
                    posts.Add(new Post
                    {
                        Title = "Plattegronden nieuwe ontwikkeling",
                        Content =
                            "De concept-plannen voor het nieuwe stadsdeel zijn nu beschikbaar voor commentaar. Laat je stem horen!",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow,
                        PanelPageId = panelPage.Id
                    });
                    break;
            }

            context.Posts.AddRange(posts);
        }

        context.SaveChanges(); // ✅ Final save
        Console.WriteLine("✅ Posts saved.");

        //Characteristic seeding
        CitizenCharacteristic male = new CitizenCharacteristic
            { CharacteristicKey = "GENDER", CharacteristicValue = "MALE" };
        CitizenCharacteristic female = new CitizenCharacteristic
            { CharacteristicKey = "GENDER", CharacteristicValue = "FEMALE" };
        CitizenCharacteristic driver = new CitizenCharacteristic
            { CharacteristicKey = "TRANSPORT", CharacteristicValue = "CAR" };
        CitizenCharacteristic biker = new CitizenCharacteristic
            { CharacteristicKey = "TRANSPORT", CharacteristicValue = "BIKE" };

        Candidate ka = new Candidate
        {
            Name = fullNameKa,
            // Gender = Gender.MALE,
            Email = "ka@kdg.be",
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2002, 09, 09), DateTimeKind.Utc),
            Municipality = "Antwerpen",
            Username = "Kaleung",
            Password = "Password123",
            // AccessCode = new AccessCode(),
            Characteristics = new List<CitizenCharacteristic> { male, driver }
        };

        Candidate said = new Candidate
        {
            Name = fullNameSaid,
            // Gender = Gender.MALE,
            Email = "said@kdg.be",
            DateOfBirth = DateTime.SpecifyKind(new DateTime(1997, 06, 21), DateTimeKind.Utc),
            Municipality = "Antwerpen",
            Username = "said",
            Password = "Password123",
            // AccessCode = new AccessCode(),
            Characteristics = new List<CitizenCharacteristic> { male, driver }
        };

        Candidate shaden = new Candidate
        {
            Name = fullNameShaden,
            // Gender = Gender.MALE,
            Email = "shaden@kdg.be",
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),
            Municipality = "Berchem",
            Username = "shaden",
            Password = "Password123",
            // AccessCode = new AccessCode(),
            Characteristics = new List<CitizenCharacteristic> { male, biker }
        };

        /*
         * Database seeding
         */

        context.Panels.Add(panel);

        context.Selections.AddRange(male, female, driver, biker);

        context.Candidates.Add(ka);
        context.Candidates.Add(said);
        context.Candidates.Add(shaden);

        //Seeding to test lottery
        context.Candidates.AddRange(
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Priya",
                    LastName = "Ng"
                },
                Characteristics = new List<CitizenCharacteristic> { female, biker }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Rayan",
                    LastName = "Boufker"
                },
                Characteristics = new List<CitizenCharacteristic> { female, driver }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Abir",
                    LastName = "Belhadj"
                },
                Characteristics = new List<CitizenCharacteristic> { male, biker }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Emelie",
                    LastName = "Klougbo"
                },
                Characteristics = new List<CitizenCharacteristic> { male, biker }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Luna",
                    LastName = "Molina"
                },
                Characteristics = new List<CitizenCharacteristic> { male, driver }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Sky",
                    LastName = "Leon"
                },
                Characteristics = new List<CitizenCharacteristic> { male, driver }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Sean",
                    LastName = "Delim"
                },
                Characteristics = new List<CitizenCharacteristic> { female, driver }
            },
            new Candidate
            {
                Name = new FullName
                {
                    FirstName = "Ryan",
                    LastName = "Van Den Bossche"
                },
                Characteristics = new List<CitizenCharacteristic> { female, biker }
            });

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
                    // Gender = Gender.MALE
                },
                new Candidate
                {
                    Name = new FullName
                    {
                        FirstName = "Jane",
                        LastName = "Smith"
                    },
                    // Gender = Gender.FEMALE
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

        // Add Questions, AnswerOptions, and Quiz
        if (!context.Questions.Any())
        {
            var answerOptions1 = new List<AnswerOption>
            {
                new AnswerOption { Description = "Burgerpanel", Weight = 10 },
                new AnswerOption { Description = "Co-creatieproces met stakeholders", Weight = 20 },
                new AnswerOption { Description = "Co-creatieproces met stakeholders", Weight = 30 }
            };

            var answerOptions2 = new List<AnswerOption>
            {
                new AnswerOption { Description = "2500 of minder", Weight = 15 },
                new AnswerOption { Description = "tussen 3500 en 4500", Weight = 25 },
                new AnswerOption { Description = "meer dan 4500", Weight = 35 }
            };

            var questions = new List<Question>
            {
                new Question { Description = "Wat is je voorkeur aanpak?", Options = answerOptions1 },
                new Question { Description = "Wat is je budget?", Options = answerOptions2 }
            };

            context.Questions.AddRange(questions);
            context.SaveChanges();
            Console.WriteLine("✅ Questions and AnswerOptions saved.");
        }

        if (!context.Suggestions.Any())
        {
            var suggestions = new List<Suggestion>
            {
                new Suggestion
                {
                    Links = "https://participatiewijzer.vng.nl/methoden/online-enquete",
                    SuggestedPolicy = "Online consultatie of enquête",
                    SuggestedProcess = "Licht participatietraject via enquête of poll",
                    Budget = 1500,
                    MinAverageWeight = 0
                },
                new Suggestion
                {
                    Links = "https://participatiekompas.nl/tools/burgerpanel",
                    SuggestedPolicy = "Burgerpanel",
                    SuggestedProcess = "Standaard participatietraject met meerdere feedbackmomenten",
                    Budget = 2500,
                    MinAverageWeight = 5
                },
                new Suggestion
                {
                    Links = "https://www.innovatiepleingemeenten.nl/toolkits/co-creatie",
                    SuggestedPolicy = "Co-creatieproces met stakeholders",
                    SuggestedProcess = "Diepgaand traject met workshops en iteraties",
                    Budget = 3500,
                    MinAverageWeight = 15
                }
            };

            context.Suggestions.AddRange(suggestions);
            context.SaveChanges();
            Console.WriteLine("✅ Suggestions saved.");
        }

        if (!context.Quizzes.Any())
        {
            var quiz = new Quiz
            {
                TotalWeight = 0,
                Questions = context.Questions.ToList(),
                Suggestion = context.Suggestions.First()
            };

            context.Quizzes.Add(quiz);
            context.SaveChanges();
            Console.WriteLine("✅ Quiz saved.");
        }
    }
}