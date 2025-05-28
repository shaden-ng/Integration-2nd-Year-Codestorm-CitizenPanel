using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.User;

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
                    SectionContent = "Een burgerpanel is een groep burgers die samenkomt om mee te denken, advies te geven of beslissingen te beïnvloeden over maatschappelijke thema's. Deelnemers worden geselecteerd op basis van diverse criteria om een representatief beeld van de samenleving te vormen. Via bijeenkomsten, enquêtes of online discussies delen zij hun mening en ervaringen, waarmee beleidsmakers en organisaties beter onderbouwde keuzes kunnen maken.",
                    ImagePath = "/images/citizenPanel2.png"
                },
                new HomePageContent
                {
                    SectionKey = "ParticipateNow",
                    SectionTitle = "Doe nu mee!",
                    SectionContent = "Wil jij invloed uitoefenen op belangrijke maatschappelijke thema's? Meld je aan voor ons burgerpanel en deel jouw mening! Om te kijken of het panel bij jou past, vragen we je om een korte test te doen. Dit duurt slechts een paar minuten en helpt ons om een diverse groep deelnemers samen te stellen. Klik hieronder om de test te starten en ontdek hoe jij kunt bijdragen!",
                    ImagePath = "/images/citizenPanelCarousel2.png"
                },
                // Add carousel sections
                new HomePageContent
                {
                    SectionKey = "Carousel1",
                    SectionTitle = "Carousel Slide 1",
                    SectionContent = "Eerste carousel afbeelding voor de homepagina",
                    ImagePath = "/images/citizenPanelCarousel1.png"
                },
                new HomePageContent
                {
                    SectionKey = "Carousel2",
                    SectionTitle = "Carousel Slide 2",
                    SectionContent = "Tweede carousel afbeelding voor de homepagina",
                    ImagePath = "/images/citizenPanelCarousel2.png"
                },
                new HomePageContent
                {
                    SectionKey = "Carousel3",
                    SectionTitle = "Carousel Slide 3",
                    SectionContent = "Derde carousel afbeelding voor de homepagina",
                    ImagePath = "/images/citizenPanelCarousel3.png"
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
        
        Admin admin2 = new Admin
        {
            Password = "Ng2004*",
            Username = "shaden@kdg.be",
            Name = fullNameShaden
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

        AdminPlatform adminPlatform = null;
        if (!context.AdminPlatform.Any())
        {
            adminPlatform = new AdminPlatform
            {
                Admins = new List<Admin>(),
                Organizations = new List<Organization>()
            };
            context.AdminPlatform.Add(adminPlatform);
        }
        else
        {
            adminPlatform = context.AdminPlatform.First();
        }
        
        if (adminPlatform == null)
        {
            adminPlatform = new AdminPlatform { Admins = new List<Admin>(), Organizations = new List<Organization>()};
            context.AdminPlatform.Add(adminPlatform);
        }

        admin.AdminPlatform = adminPlatform;
        adminPlatform.Admins.Add(admin);

        admin2.AdminPlatform = adminPlatform;
        
        Organization markOrganization = new Organization
        {
            Username = "mark@kdg.be",
            Password = "Password123*",
            IdentityUserId = "mark@kdg.be",
            OrganizationName = "CodeStorm",
            AdminPlatform = adminPlatform
        };

        Organization saidOrganization = new Organization
        {
            Username = "saidOrganization@kdg.be",
            Password = "Password123*",
            IdentityUserId = "saidOrganization@kdg.be",
            AdminPlatform = adminPlatform
        };
        Organization kaOrganization = new Organization
        {
            Username = "leung@kdg.be",
            Password = "Password123*",
            IdentityUserId = "leung@kdg.be",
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
        //Characteristics seeding
        //Characteristic seeding
        CitizenCharacteristic male = new CitizenCharacteristic { CharacteristicKey = "GENDER", CharacteristicValue = "MALE" };
        CitizenCharacteristic female = new CitizenCharacteristic { CharacteristicKey = "GENDER", CharacteristicValue = "FEMALE" };
        CitizenCharacteristic driver = new CitizenCharacteristic { CharacteristicKey = "TRANSPORT", CharacteristicValue = "CAR" };
        CitizenCharacteristic biker = new CitizenCharacteristic { CharacteristicKey = "TRANSPORT", CharacteristicValue = "BIKE" };
        context.Characteristics.AddRange(male,female,driver,biker);
        
        //Seeding to test lottery
        var cand1 = new Candidate
        {
            Name = new FullName { FirstName = "Jane", LastName = "Doe" },
            Characteristics = new List<CitizenCharacteristic> { female, biker },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),
        };
        var cand2 = new Candidate
        {
            Name = new FullName { FirstName = "Janet", LastName = "Done" },
            Characteristics = new List<CitizenCharacteristic> { female, driver },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),

        };
        var cand3 = new Candidate
        {
            Name = new FullName { FirstName = "John", LastName = "Joe" },
            Characteristics = new List<CitizenCharacteristic> { male, biker },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),

        };
        var cand4 = new Candidate
        {
            Name = new FullName { FirstName = "Joe", LastName = "Deer" },
            Characteristics = new List<CitizenCharacteristic> { male, biker },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),

        };
        var cand5 = new Candidate
        {
            Name = new FullName { FirstName = "Jake", LastName = "Boe" },
            Characteristics = new List<CitizenCharacteristic> { male, driver },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),
        };
        var cand6 = new Candidate
        {
            Name = new FullName { FirstName = "Jock", LastName = "Bike" },
            Characteristics = new List<CitizenCharacteristic> { male, driver },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),
        };
        var cand7 = new Candidate
        {
            Name = new FullName { FirstName = "Jace", LastName = "Moe" },
            Characteristics = new List<CitizenCharacteristic> { female, driver },
            DateOfBirth = DateTime.SpecifyKind(new DateTime(2001, 04, 05), DateTimeKind.Utc),

        };
        var cand8 = new Candidate
        { 
            Name = new FullName{FirstName="Joanne",LastName="Soso"},
            Characteristics = new List<CitizenCharacteristic>{female, biker}, 
            DateOfBirth =  DateTime.SpecifyKind(new DateTime(2001,04,05), DateTimeKind.Utc), 
        };
        
        context.AddRange(cand1,cand2,cand3,cand4,cand5,cand6,cand7,cand8);
        context.SaveChanges();
        
        //Creating criteria for lottery
        Criteria maleCriteria = new Criteria
        {
            CriteriaDescription = "Man",
            CitizenCharacteristic = new List<CitizenCharacteristic>{male},
            Percentage = 50
        };
        Criteria femaleCriteria = new Criteria
        {
            CriteriaDescription = "Vrouw",
            CitizenCharacteristic = new List<CitizenCharacteristic>{female},
            Percentage = 50
        };
        Criteria bikerCriteria = new Criteria
        {
            CriteriaDescription = "Fietser",
            CitizenCharacteristic = new List<CitizenCharacteristic>{biker},
            Percentage = 50
        };
        Criteria driverCriteria = new Criteria
        {
            CriteriaDescription = "Autobestuurder",
            CitizenCharacteristic = new List<CitizenCharacteristic>{driver},
            Percentage = 25
        };
        context.Criteria.AddRange(maleCriteria,femaleCriteria,bikerCriteria,driverCriteria);
        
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
                PanelCriteria = new PanelCriteria(),
            },
            new Panel
            {
                Name = "Federale Partijfinanciering",
                Description = "Dit panel richt zich op het analyseren en verbeteren...",
                Size = 100,
                Logo = "/images/citizenPanel4.png",
                LotteryCategory = lotteryCategory,
                PanelManager = kaOrganization,
            },
            new Panel
            {
                Name = "Toekomst van Mobiliteit",
                Description = "Dit panel onderzoekt innovatieve en duurzame manieren...",
                Size = 120,
                Logo = "/images/citizenPanel6.jpg",
                LotteryCategory = lotteryCategory,
                PanelManager = kaOrganization,
                PanelCriteria = new PanelCriteria(),
            },
            new Panel
            {
                Name = "Sociale Inclusie en Gemeenschap",
                Description = "Het panel streeft naar meer sociale cohesie...",
                Size = 4,
                Logo = "/images/citizenPanel3.jpeg",
                LotteryCategory = lotteryCategory,
                PanelManager = saidOrganization,
                ReserveesList = new List<Candidate>{cand1,cand2,cand3,cand4,cand5,cand6,cand7,cand8},
                PanelCriteria = new PanelCriteria
                {
                    Criterias = {maleCriteria,femaleCriteria,driverCriteria,bikerCriteria},
                    Crossed = false
                },
                MembersAmount = 4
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
        
        // RecommendationResult recommendation1 = new RecommendationResult
        // {
        //     Title = "Aanbeveling voor duurzame energie",
        //     Description = "We bevelen aan om meer te investeren in zonne-energieprojecten in de gemeente.",
        //     Status = Status.ACTIVE,
        //     SelectedVoteOptionType = VoteOptionType.OPINION, 
        //     Period = new Period
        //     {
        //         StartDate = DateTime.UtcNow,
        //         EndDate = DateTime.UtcNow.AddDays(7)
        //     },
        //     VoteOptions = new List<VoteOption>
        //     {
        //         new VoteOption
        //         {
        //             VoteOptionType = VoteOptionType.OPINION,
        //             AgreeCount = 0,
        //             DisagreeCount = 0,
        //             NeutralCount = 0
        //         }
        //     }
        // };
        
        // context.Recommendations.Add(recommendation1);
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
                // InformationType = type,
                Status = Status.ACTIVE,
                Recommendations = new List<Recommendation>(),
                Panel = panels[i]
            };

            panelPages.Add(panelPage);
        }

        // panelPages[0].Recommendations.Add(recommendation1);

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
                    Content = "Afgelopen dinsdag vond onze eerste bijeenkomst plaats. We hebben kennisgemaakt en de belangrijkste thema's besproken. De energie in de groep was fantastisch!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Belangrijke documenten beschikbaar",
                    Content = "Alle deelnemers kunnen nu de achtergronddocumenten downloaden via de panelpagina. Neem deze zeker door voor onze volgende sessie.",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Tussenstand: eerste aanbevelingen",
                    Content = "We hebben de eerste concept-aanbevelingen geformuleerd. Deze worden momenteel intern besproken en binnenkort met jullie gedeeld.",
                    IsPublic = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Inspirerende gastspreker bevestigd",
                    Content = "Voor onze volgende sessie hebben we een expert op het gebied van " + panelPage.Panel.Name.Split(' ').First() + " uitgenodigd. Meer details volgen snel!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-14),
                    PanelPageId = panelPage.Id
                },
                new Post
                {
                    Title = "Terugblik vorige sessie",
                    Content = "In onze laatste bijeenkomst hebben we vooral gefocust op praktische oplossingen. Er kwamen veel creatieve ideeën naar voren!",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-21),
                    PanelPageId = panelPage.Id
                }
            };

            // Add panel-specific posts
            switch (panelPage.Panel.Name)
            {
                case "Duurzaamheid en Klimaat":
                    posts.Add(new Post {
                        Title = "Excursie naar duurzaam bedrijf",
                        Content = "We organiseren een bezoek aan een lokaal bedrijf dat vooroploopt in circulaire economie. Interesse? Meld je aan via de link in je mailbox.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        PanelPageId = panelPage.Id
                    });
                    break;
                    
                case "Federale Partijfinanciering":
                    posts.Add(new Post {
                        Title = "Nieuwe cijfers beschikbaar",
                        Content = "De meest recente financiële overzichten van politieke partijen zijn toegevoegd aan onze documentenbank.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        PanelPageId = panelPage.Id
                    });
                    break;
                    
                case "Toekomst van Mobiliteit":
                    posts.Add(new Post {
                        Title = "Verkeersmetingen in uw buurt",
                        Content = "De eerste resultaten van onze verkeerstellingen zijn binnen. Deze vormen belangrijke input voor onze aanbevelingen.",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-4),
                        PanelPageId = panelPage.Id
                    });
                    break;
                    
                case "Sociale Inclusie en Gemeenschap":
                    posts.Add(new Post {
                        Title = "Community activiteit gepland",
                        Content = "We organiseren een buurtbijeenkomst om meer input te verzamelen. Alle panelleden zijn van harte welkom!",
                        IsPublic = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        PanelPageId = panelPage.Id
                    });
                    break;
                    
                case "Participatie bij Stedelijke Planning":
                    posts.Add(new Post {
                        Title = "Plattegronden nieuwe ontwikkeling",
                        Content = "De concept-plannen voor het nieuwe stadsdeel zijn nu beschikbaar voor commentaar. Laat je stem horen!",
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

        //context.Characteristics.AddRange(male, female, driver, biker);

        context.Candidates.Add(ka);
        context.Candidates.Add(said);
        context.Candidates.Add(shaden);

        //Seeding to test lottery
        /*context.Candidates.AddRange(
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
            });*/

        context.SaveChanges();

        /*
         *
         */
        

        //Adding candidates to panel
        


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

        var quiz1 = new Quiz
        {
            Title = "Verkenning Burgerpanels",
            Description = "Eerste set vragen voor de verkenning.",
            // Questions = questionsForQuiz1
        };
        context.Quizzes.Add(quiz1);
        Console.WriteLine("✅ Quiz1 with original questions saved.");
            
        var quiz2 = new Quiz
        {
            Title = "Ambitieniveau Bepaling Quiz",
            Description = "Vragen ter bepaling van het ambitieniveau.",
            // Questions = questionsForQuiz2
        };
        context.Quizzes.Add(quiz2);
        Console.WriteLine("✅ Quiz2 with new questions saved.");
            
        context.SaveChanges();
        
        // Add Questions, AnswerOptions
        // Seed original questions for Quiz1
        if (!context.Questions.Any(q => q.Description == "Wat is je voorkeur aanpak?" || q.Description == "Wat is je budget?"))
        {
            var answerOptionsOriginal1 = new List<AnswerOption>
            {
                new AnswerOption { Description = "Burgerpanel", Weight = 5 },
                new AnswerOption { Description = "Co-creatieproces met stakeholders", Weight = 12 },
                new AnswerOption { Description = "Co-creatieproces met stakeholders", Weight = 20 }
            };

            var answerOptionsOriginal2 = new List<AnswerOption>
            {
                new AnswerOption { Description = "2500 of minder", Weight = 5 },
                new AnswerOption { Description = "tussen 3500 en 4500", Weight = 12 },
                new AnswerOption { Description = "meer dan 4500", Weight = 20 }
            };

            var originalQuestions = new List<Question>
            {
                new Question { Description = "Wat is je voorkeur aanpak?", Options = answerOptionsOriginal1, QuizId = 2},
                new Question { Description = "Wat is je budget?", Options = answerOptionsOriginal2, QuizId = 2}
            };

            context.Questions.AddRange(originalQuestions);
            context.SaveChanges();
            Console.WriteLine("✅ Original Questions and AnswerOptions saved for Quiz1.");
        }
        
        // Seed new questions for Quiz2
        var newQuestion1Description = "Beschik je als organisator nog over minstens 6 maanden voordat de input van de participatie klaar moet zijn voor de politieke besluitvorming?";
        var newQuestion2Description = "Is de gemeente bereid om de realisatie van de voorstellen van het burgerpanel ernstig te overwegen en minstens publiek te motiveren waarom dat niet is gebeurd?";
        var newQuestion3Description = "Wat is de bedoeling van het participatieproces bij dit vraagstuk?";

        if (!context.Questions.Any(q => q.Description == newQuestion1Description))
        {
            var answerOptionsNew1 = new List<AnswerOption>
            {
                new AnswerOption { Description = "JA", Value = "JA", Weight = 10 },
                new AnswerOption { Description = "NEE", Value = "NEE", Weight = 0 }
            };
            context.Questions.Add(new Question { Description = newQuestion1Description, Options = answerOptionsNew1, QuizId = 1});
            Console.WriteLine($"✅ Question '{newQuestion1Description}' saved for Quiz2.");
        }

        if (!context.Questions.Any(q => q.Description == newQuestion2Description))
        {
            var answerOptionsNew2 = new List<AnswerOption>
            {
                new AnswerOption { Description = "JA", Value = "JA", Weight = 10 },
                new AnswerOption { Description = "NEE", Value = "NEE", Weight = 0 }
            };
            context.Questions.Add(new Question { Description = newQuestion2Description, Options = answerOptionsNew2, QuizId = 1});
            Console.WriteLine($"✅ Question '{newQuestion2Description}' saved for Quiz2.");
        }

        if (!context.Questions.Any(q => q.Description == newQuestion3Description))
        {
            var answerOptionsNew3 = new List<AnswerOption>
            {
                new AnswerOption { Description = "We willen de mening horen van al wie vrijwillig wil deelnemen aan het debat. Iedereen moet kunnen deelnemen.", Value = "A", Weight = 0 },
                new AnswerOption { Description = "We willen de mening horen van doelgroepen die vaak afwezig blijven bij participatie.", Value = "B", Weight = 5 },
                new AnswerOption { Description = "We willen de mening horen een representatief staal van participanten horen.", Value = "E", Weight = 10 }
            };
            context.Questions.Add(new Question { Description = newQuestion3Description, Options = answerOptionsNew3, QuizId = 1});
            Console.WriteLine($"✅ Question '{newQuestion3Description}' saved for Quiz2.");
        }
        context.SaveChanges();
        
        // if (!context.Quizzes.Any())
        // {
        //     var newQuestionDescriptions = new List<string> { newQuestion1Description, newQuestion2Description, newQuestion3Description };
        //     var questionsForQuiz1 = context.Questions
        //                                    .Where(q => newQuestionDescriptions.Contains(q.Description))
        //                                    .ToList();
        //
        //     var originalQuestionDescriptions = new List<string> { "Wat is je voorkeur aanpak?", "Wat is je budget?" };
        //     var questionsForQuiz2 = context.Questions
        //                                    .Where(q => originalQuestionDescriptions.Contains(q.Description))
        //                                    .ToList();
        //     
        //     
        // }
        // Seed Quiz1 with original questions
        quiz2.Questions =
            context.Questions
                .Where(q => q.Description == "Wat is je voorkeur aanpak?" || q.Description == "Wat is je budget?")
                .ToList();
        context.SaveChanges();
        
        // Seed Quiz2 with new questions
        quiz1.Questions =
            context.Questions
                .Where(q => q.Description == newQuestion1Description || q.Description == newQuestion2Description || q.Description == newQuestion3Description)
                .ToList();
        context.SaveChanges();

        // Seed ProcessPhaseTypes if they don't exist
        if (!context.ProcessPhaseTypes.Any())
        {
            var phaseTypes = new List<ProcessPhaseType>
            {
                new ProcessPhaseType { Name = "Rekruteren van deelnemers"},
                new ProcessPhaseType { Name = "Bijeenkomsten organiseren"},
                new ProcessPhaseType { Name = "Dataverzameling en analyse"},
                new ProcessPhaseType { Name = "Communicatie en disseminatie"}
            };
    
            context.ProcessPhaseTypes.AddRange(phaseTypes);
            context.SaveChanges();
            Console.WriteLine("✅ ProcessPhaseTypes saved.");
        }

        // Seed AmbitionLevels and ProcessPhaseDetails
        if (!context.AmbitionLevels.Any())
        {
            var processPhaseTypes = context.ProcessPhaseTypes.ToList();
            if (!processPhaseTypes.Any())
            {
                Console.WriteLine("Error: ProcessPhaseTypes are not seeded. Cannot seed AmbitionLevels.");
            }
            else
            {
                var ambitionLevels = new List<AmbitionLevel>
                {
                    new AmbitionLevel
                    {
                        Name = "Basis Participatie",
                        MinScore = 0,
                        MaxScore = 20,
                        PhaseDetails = new List<ProcessPhase>
                        {
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Rekruteren van deelnemers").Id,
                                Description = "Eenvoudige rekrutering via online kanalen.",
                                EstimatedBudget = 500,
                                PlatformFeatureLinks = "[]" 
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Bijeenkomsten organiseren").Id,
                                Description = "Eén online informatiebijeenkomst.",
                                EstimatedBudget = 300,
                                PlatformFeatureLinks = "[]"
                            }
                        }
                    },
                    new AmbitionLevel
                    {
                        Name = "Gemiddelde Participatie",
                        MinScore = 21,
                        MaxScore = 40,
                        PhaseDetails = new List<ProcessPhase>
                        {
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Rekruteren van deelnemers").Id,
                                Description = "Uitgebreidere rekrutering via meerdere kanalen, inclusief offline.",
                                EstimatedBudget = 1000,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/RekruteringTool\"]"
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Bijeenkomsten organiseren").Id,
                                Description = "Meerdere fysieke en online bijeenkomsten met interactieve workshops.",
                                EstimatedBudget = 1500,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/MeetingPlanner\", \"/PlatformFeatures/WorkshopMaterials\"]"
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Dataverzameling en analyse").Id,
                                Description = "Enquêtes en interviews, basis data-analyse.",
                                EstimatedBudget = 700,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/SurveyTool\"]"
                            }
                        }
                    },
                    new AmbitionLevel
                    {
                        Name = "Uitgebreide Participatie",
                        MinScore = 41,
                        MaxScore = 60, // Assuming max score from two questions (30+35=65) can be higher
                        PhaseDetails = new List<ProcessPhase>
                        {
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Rekruteren van deelnemers").Id,
                                Description = "Zeer uitgebreide en gerichte rekrutering, inclusief samenwerking met maatschappelijke organisaties.",
                                EstimatedBudget = 2000,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/AdvancedRekrutering\", \"/PlatformFeatures/PartnerPortaal\"]"
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Bijeenkomsten organiseren").Id,
                                Description = "Intensief traject van bijeenkomsten, co-creatie sessies en deliberatieve processen.",
                                EstimatedBudget = 3000,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/CoCreationSuite\", \"/PlatformFeatures/DeliberationPlatform\"]"
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Dataverzameling en analyse").Id,
                                Description = "Diepgaande kwalitatieve en kwantitatieve dataverzameling en -analyse, inclusief rapportage.",
                                EstimatedBudget = 1500,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/AdvancedAnalytics\", \"/PlatformFeatures/ReportingDashboard\"]"
                            },
                            new ProcessPhase
                            {
                                ProcessPhaseTypeId = processPhaseTypes.First(p => p.Name == "Communicatie en disseminatie").Id,
                                Description = "Brede communicatie van resultaten via diverse kanalen, publieksevenement.",
                                EstimatedBudget = 1000,
                                PlatformFeatureLinks = "[\"/PlatformFeatures/CommsTool\", \"/PlatformFeatures/EventManagement\"]"
                            }
                        }
                    }
                };
        
                context.AmbitionLevels.AddRange(ambitionLevels);
                context.SaveChanges();
                Console.WriteLine("✅ AmbitionLevels and ProcessPhaseDetails saved.");
            }
        }

        // Seed PolicyResource and PolicyResourceRule for testing
        if (!context.Set<PolicyResource>().Any())
        {
            // Create policy resources
            var openDialogue = new PolicyResource
            {
                Name = "Open Dialoog",
                Description = "Een methode waarbij burgers vrijwillig kunnen deelnemen aan open discussies over beleidskwesties.",
                SuitabilityFeedback = "Dit methode is geschikt voor open participatie en informele discussies.",
                UnsuitabilityFeedback = "Dit methode past minder goed bij uw doelstellingen."
            };
            
            var citizenPanel = new PolicyResource
            {
                Name = "Burgerpanel",
                Description = "Een zorgvuldig geselecteerde groep burgers die representatief is voor de bevolking en diepgaand over een vraagstuk delibereert.",
                SuitabilityFeedback = "Dit methode is geschikt voor een grondig deliberatief proces.",
                UnsuitabilityFeedback = "Dit methode past minder goed bij uw voorwaarden of doelstellingen."
            };
            
            var focusGroup = new PolicyResource
            {
                Name = "Focusgroep",
                Description = "Kleinschalige discussiegroepen gericht op specifieke doelgroepen of onderwerpen.",
                SuitabilityFeedback = "Dit methode is geschikt voor gerichte discussies met specifieke groepen.",
                UnsuitabilityFeedback = "Dit methode past minder goed bij uw doelstellingen."
            };
            
            context.Add(openDialogue);
            context.Add(citizenPanel);
            context.Add(focusGroup);
            context.SaveChanges();
            
            // Get the actual question IDs from the database
            var timeQuestion = context.Questions.FirstOrDefault(q => 
                q.Description.Contains("voldoende vrije tijd") || 
                q.Description.Contains("minstens 6 maanden"));
        
            var commitmentQuestion = context.Questions.FirstOrDefault(q => 
                q.Description.Contains("engageren") || 
                q.Description.Contains("gemeente bereid"));
        
            var goalQuestion = context.Questions.FirstOrDefault(q => 
                q.Description.Contains("belangrijkste doel") || 
                q.Description.Contains("bedoeling van het participatieproces"));
    
            if (timeQuestion == null || commitmentQuestion == null || goalQuestion == null)
            {
                Console.WriteLine("❌ Error: Required questions not found in database!");
                return;
            }
    
            Console.WriteLine($"Using questions - Time: {timeQuestion.Id}, Commitment: {commitmentQuestion.Id}, Goal: {goalQuestion.Id}");
            
            // Create rules with correct question IDs
            var citizenPanelTimeRule = new PolicyResourceRule
            {
                PolicyResourceId = citizenPanel.Id,
                PolicyResource = citizenPanel,
                RuleName = "Voldoende voorbereidingstijd",
                AdviceIfConditionMet = "Er is onvoldoende voorbereidingstijd voor een burgerpanel.",
                AdviceIfConditionNotMet = "Er is voldoende tijd voor een goed burgerpanel proces.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = timeQuestion.Id, // Question 1 about time availability
                        RequiredAnswerValue = "NEE" // "NEE" means not enough time, and we want this to trigger unsuitability
                    }
                }
            };
            
            var citizenPanelCommitmentRule = new PolicyResourceRule
            {
                PolicyResourceId = citizenPanel.Id,
                PolicyResource = citizenPanel,
                RuleName = "Voldoende commitment",
                AdviceIfConditionMet = "Er is onvoldoende commitment om de resultaten van het burgerpanel serieus te nemen.",
                AdviceIfConditionNotMet = "Er is voldoende commitment van de gemeente om de resultaten serieus te nemen.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = commitmentQuestion.Id, // Question 2 about commitment
                        RequiredAnswerValue = "NEE" // "NEE" means not enough commitment
                    }
                }
            };
            
            var citizenPanelGoalRule = new PolicyResourceRule
            {
                PolicyResourceId = citizenPanel.Id,
                PolicyResource = citizenPanel,
                RuleName = "Passend participatiedoel",
                AdviceIfConditionMet = "Het participatiedoel (open deelname voor iedereen) past minder goed bij de methodiek van burgerpanels.",
                AdviceIfConditionNotMet = "Het burgerpanel past goed bij uw participatiedoel.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = goalQuestion.Id, // Question 3 about participation goal
                        RequiredAnswerValue = "A" // Option A is about open participation for everyone
                    }
                }
            };
            
            // Rules for Open Dialogue - suitable when goal is open participation
            var openDialogueGoalRule = new PolicyResourceRule
            {
                PolicyResourceId = openDialogue.Id,
                PolicyResource = openDialogue,
                RuleName = "Geschikt voor open participatie",
                AdviceIfConditionMet = "Open Dialoog past uitstekend bij uw doel om iedereen te laten deelnemen aan het debat.",
                LeadsToUnsuitability = false,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = goalQuestion.Id, // Question 3 about participation goal
                        RequiredAnswerValue = "A" // Option A is about open participation for everyone
                    }
                }
            };
            
            // Rules for Open Dialogue - unsuitable when goal is NOT open participation
            var openDialogueUnsuitabilityRuleB = new PolicyResourceRule
            {
                PolicyResourceId = openDialogue.Id,
                PolicyResource = openDialogue,
                RuleName = "Minder geschikt voor specifieke doelgroepen",
                AdviceIfConditionMet = "Open Dialoog is minder geschikt wanneer uw doel is om specifieke doelgroepen te bereiken die vaak afwezig blijven bij participatie.",
                AdviceIfConditionNotMet = "Open Dialoog kan passen bij uw participatiedoel.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = 3,
                        RequiredAnswerValue = "B" // Option B is about reaching underrepresented groups
                    }
                }
            };
            
            var openDialogueUnsuitabilityRuleC = new PolicyResourceRule
            {
                PolicyResourceId = openDialogue.Id,
                PolicyResource = openDialogue,
                RuleName = "Minder geschikt voor leren over beleidsproces",
                AdviceIfConditionMet = "Open Dialoog is minder geschikt wanneer uw primaire doel is om te leren over het beleidsproces.",
                AdviceIfConditionNotMet = "Open Dialoog kan passen bij uw participatiedoel.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = 3,
                        RequiredAnswerValue = "C" // Option C is about learning about policy process
                    }
                }
            };
            
            // Rules for Focus Group - suitable when goal is to hear from underrepresented groups
            var focusGroupGoalRule = new PolicyResourceRule
            {
                PolicyResourceId = focusGroup.Id,
                PolicyResource = focusGroup,
                RuleName = "Geschikt voor specifieke doelgroepen",
                AdviceIfConditionMet = "Focusgroepen zijn zeer geschikt voor uw doel om specifieke doelgroepen te bereiken die vaak afwezig blijven bij participatie.",
                LeadsToUnsuitability = false,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = 3, // Question 3 about participation goal
                        RequiredAnswerValue = "B" // Option B is about reaching underrepresented groups
                    }
                }
            };
            
            // Rules for Focus Group - unsuitable for other goals
            var focusGroupUnsuitabilityRuleA = new PolicyResourceRule
            {
                PolicyResourceId = focusGroup.Id,
                PolicyResource = focusGroup,
                RuleName = "Minder geschikt voor open participatie",
                AdviceIfConditionMet = "Focusgroepen zijn minder geschikt wanneer uw doel is om iedereen te laten deelnemen aan het debat.",
                AdviceIfConditionNotMet = "Focusgroepen kunnen passen bij uw participatiedoel.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = 3,
                        RequiredAnswerValue = "A" // Option A is about open participation for everyone
                    }
                }
            };
            
            var focusGroupUnsuitabilityRuleC = new PolicyResourceRule
            {
                PolicyResourceId = focusGroup.Id,
                PolicyResource = focusGroup,
                RuleName = "Minder geschikt voor leren over beleidsproces",
                AdviceIfConditionMet = "Focusgroepen zijn minder geschikt wanneer uw primaire doel is om te leren over het beleidsproces.",
                AdviceIfConditionNotMet = "Focusgroepen kunnen passen bij uw participatiedoel.",
                LeadsToUnsuitability = true,
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition
                    {
                        QuestionId = 3,
                        RequiredAnswerValue = "C" // Option C is about learning about policy process
                    }
                }
            };
            
            context.Add(citizenPanelTimeRule);
            context.Add(citizenPanelCommitmentRule);
            context.Add(citizenPanelGoalRule);
            context.Add(openDialogueGoalRule);
            context.Add(openDialogueUnsuitabilityRuleB);
            context.Add(openDialogueUnsuitabilityRuleC);
            context.Add(focusGroupGoalRule);
            context.Add(focusGroupUnsuitabilityRuleA);
            context.Add(focusGroupUnsuitabilityRuleC);
            
            context.SaveChanges();
            Console.WriteLine("✅ PolicyResources and Rules seeded.");
        }
        else
        {
            Console.WriteLine("ℹ️ PolicyResources already exist.");
        }
        
        // Ensure Questions for the Exploration Quiz exist
        const string timeQuestionText = "Heeft u voldoende vrije tijd om deel te nemen aan meerdere sessies en voorbereidend werk?";
        const string commitmentQuestionText = "Bent u bereid om u te engageren voor de volledige duur van het panelproces?";
        const string goalQuestionText = "Wat is uw belangrijkste doel om deel te nemen aan een burgerpanel?";
        
        var qTime = context.Questions.FirstOrDefault(q => q.Description == timeQuestionText);
        if (qTime == null)
        {
            qTime = new Question { Description = timeQuestionText, QuizId = 1,Options = new List<AnswerOption> { new AnswerOption { Value = "JA", Description = "Ja" }, new AnswerOption { Value = "NEE", Description = "Nee" }} };
            context.Questions.Add(qTime);
        }
        
        var qCommitment = context.Questions.FirstOrDefault(q => q.Description == commitmentQuestionText);
        if (qCommitment == null)
        {
            qCommitment = new Question { Description = commitmentQuestionText, QuizId = 1,Options = new List<AnswerOption> { new AnswerOption { Value = "JA", Description = "Ja" }, new AnswerOption { Value = "NEE", Description = "Nee" }} };
            context.Questions.Add(qCommitment);
        }
        
        var qGoal = context.Questions.FirstOrDefault(q => q.Description == goalQuestionText);
        if (qGoal == null)
        {
            qGoal = new Question { Description = goalQuestionText, QuizId = 1,Options = new List<AnswerOption> {
                new AnswerOption { Value = "A", Description = "A. Ik wil mijn mening delen en gehoord worden." },
                new AnswerOption { Value = "B", Description = "B. Ik wil bijdragen aan concrete oplossingen." },
                new AnswerOption { Value = "C", Description = "C. Ik wil leren over het beleidsproces." }
            }};
            context.Questions.Add(qGoal);
        }
        context.SaveChanges();
        Console.WriteLine("✅ Exploration Quiz questions ensured/updated.");
        
        // Ensure "Burgerpanel" PolicyResource exists
        var burgerpanelResource = context.PolicyResources.FirstOrDefault(pr => pr.Name == "Burgerpanel");
        if (burgerpanelResource == null)
        {
            burgerpanelResource = new PolicyResource
            {
                Name = "Burgerpanel",
                Description = "Een zorgvuldig geselecteerde groep burgers die representatief is voor de bevolking en diepgaand over een vraagstuk delibereert.",
                SuitabilityFeedback = "Dit methode is geschikt voor een grondig deliberatief proces.",
                UnsuitabilityFeedback = "Dit methode past minder goed bij uw voorwaarden of doelstellingen."
            };
            context.PolicyResources.Add(burgerpanelResource);
            context.SaveChanges();
            Console.WriteLine("✅ Burgerpanel PolicyResource ensured/updated.");
        }
        
        // Explicitly define/update critical rules for Burgerpanel
        
        // Rule 1: Time (Question: qTime, Answer: "NEE" => Unsuitable)
        var ruleTimeName = "Burgerpanel Specifieke Tijdsvereiste (NEE Ongeschikt)";
        var ruleTime = context.PolicyResourceRules
            .Include(r => r.Conditions)
            .FirstOrDefault(r => r.PolicyResourceId == burgerpanelResource.Id && r.RuleName == ruleTimeName);
        if (ruleTime == null)
        {
            ruleTime = new PolicyResourceRule
            {
                PolicyResourceId = burgerpanelResource.Id,
                RuleName = ruleTimeName,
                LeadsToUnsuitability = true,
                AdviceIfConditionMet = "Burgerpanels vereisen doorgaans een significant tijdsengagement. Dit lijkt momenteel niet overeen te komen met uw beschikbaarheid.",
                AdviceIfConditionNotMet = "Uw beschikbaarheid lijkt voldoende voor deelname aan een burgerpanel.",
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition { QuestionId = qTime.Id, RequiredAnswerValue = "NEE" }
                }
            };
            context.PolicyResourceRules.Add(ruleTime);
        }
        
        // Rule 2: Commitment (Question: qCommitment, Answer: "NEE" => Unsuitable)
        var ruleCommitmentName = "Burgerpanel Specifieke Commitmentvereiste (NEE Ongeschikt)";
        var ruleCommitment = context.PolicyResourceRules
            .Include(r => r.Conditions)
            .FirstOrDefault(r => r.PolicyResourceId == burgerpanelResource.Id && r.RuleName == ruleCommitmentName);
        if (ruleCommitment == null)
        {
            ruleCommitment = new PolicyResourceRule
            {
                PolicyResourceId = burgerpanelResource.Id,
                RuleName = ruleCommitmentName,
                LeadsToUnsuitability = true,
                AdviceIfConditionMet = "Deelname aan een burgerpanel vraagt om een zeker commitment. Als u aangeeft dit niet te kunnen/willen opbrengen, is dit methode minder geschikt.",
                AdviceIfConditionNotMet = "Uw commitment lijkt passend voor een burgerpanel.",
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition { QuestionId = qCommitment.Id, RequiredAnswerValue = "NEE" }
                }
            };
            context.PolicyResourceRules.Add(ruleCommitment);
        }
        
        // Rule 3: Goal (Question: qGoal, Answer: "A" => Unsuitable)
        var ruleGoalAName = "Burgerpanel Specifiek Doel A (A Ongeschikt)";
        var ruleGoalA = context.PolicyResourceRules
            .Include(r => r.Conditions)
            .FirstOrDefault(r => r.PolicyResourceId == burgerpanelResource.Id && r.RuleName == ruleGoalAName);
        if (ruleGoalA == null)
        {
            ruleGoalA = new PolicyResourceRule
            {
                PolicyResourceId = burgerpanelResource.Id,
                RuleName = ruleGoalAName,
                LeadsToUnsuitability = true,
                AdviceIfConditionMet = "Hoewel uw mening waardevol is, is het primaire doel van een burgerpanel vaak breder dan enkel meningsuiting en kan een ander type engagement vereisen als dit uw enige doel is.",
                AdviceIfConditionNotMet = "Uw doelstelling voor deelname kan passen binnen een burgerpanel, mits het niet conflicteert met andere vereisten.",
                Conditions = new List<RuleCondition>
                {
                    new RuleCondition { QuestionId = qGoal.Id, RequiredAnswerValue = "A" }
                }
            };
            context.PolicyResourceRules.Add(ruleGoalA);
        }
        
        context.SaveChanges();
        Console.WriteLine("✅ Critical Burgerpanel rules ensured/updated.");
        
        // Create PanelMember if it doesn't exist
        if (!context.PanelMembers.Any(pm => pm.Email == "said.khalaf@student.kdg.be" || 
                                           pm.Email == "lid2@example.com" || 
                                           pm.Email == "lid3@example.com"))
        {
            var members = new List<PanelMember>
            {
                new PanelMember
                {
                    Email = "said.khalaf@student.kdg.be",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1990, 1, 15), DateTimeKind.Utc),
                    Name = new FullName { FirstName = "Said", LastName = "Khalaf" },
                    Gender = Gender.MALE,
                    Municipality = "Antwerpen",
                    Username = "said.khalaf",
                    Password = "Password123",
                    Votes = new List<Vote>(),
                    SecurityCode = "SEC123",
                    PanelId = 4
                },
                new PanelMember
                {
                    Email = "ka.leung@student.kdg.be",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1985, 5, 20), DateTimeKind.Utc),
                    Name = new FullName
                    {
                        FirstName = "Ka", LastName = "Leung"
                    },
                    Gender = Gender.MALE,
                    Municipality = "Gent",
                    SecurityCode = "SEC456",
                    Username = "ka.leung",
                    Password = "Password123",
                    Votes = new List<Vote>(),
                    PanelId = 4
                },
                new PanelMember
                {
                    Email = "anass.elhamdaoui@student.kdg.be",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1995, 8, 10), DateTimeKind.Utc),
                    Name = new FullName
                    {
                        FirstName = "Anass", LastName = "Elhamdaoui"
                    },
                    Gender = Gender.MALE,
                    Municipality = "Brussel",
                    SecurityCode = "SEC789",
                    Username = "anass.elhamdaoui",
                    Password = "Password123",
                    Votes = new List<Vote>(),
                    PanelId = 4
                }, 
                new PanelMember
                {
                    Email = "mark.ng@student.kdg.be",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(2004, 8, 10), DateTimeKind.Utc),
                    Name = new FullName
                    {
                        FirstName = "Mark", LastName = "Ng"
                    },
                    Gender = Gender.MALE,
                    Municipality = "Brussel",
                    SecurityCode = "SEC789",
                    Username = "mark.ng",
                    Password = "Password123",
                    Votes = new List<Vote>(),
                    PanelId = 4
                },
                new PanelMember
                {
                    Email = "jori.roos@student.kdg.be",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(2004, 8, 10), DateTimeKind.Utc),
                    Name = new FullName
                    {
                        FirstName = "Jori", LastName = "Roos"
                    },
                    Gender = Gender.ANONYMOUS,
                    Municipality = "Brussel",
                    SecurityCode = "SEC789",
                    Username = "jori.roos",
                    Password = "Password123",
                    Votes = new List<Vote>(),
                    PanelId = 4
                }
            };

            context.PanelMembers.AddRange(members);
            // Also add to Panel's Members collection
            var neededPanel = context.Panels.Include(p => p.Members).FirstOrDefault(p => p.Id == 4);
            if (neededPanel != null)
            {
                if (neededPanel.Members == null)
                {
                    neededPanel.Members = new List<PanelMember>();
                }
        
                foreach (var member in members)
                {
                    neededPanel.Members.Add(member);
                }
            }
            else
            {
                Console.WriteLine("⚠️ Panel with ID 4 not found.");
            }
    
            context.SaveChanges();
            Console.WriteLine("✅ PanelMembers saved and added to Panel.");
        }
        else
        {
            Console.WriteLine("ℹ️ PanelMembers already exist.");
        }
        
    }
}