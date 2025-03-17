using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;

using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.EF;

public class DataSeeder
    {
        public static void Seed(PanelAppDbContext context)
        {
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