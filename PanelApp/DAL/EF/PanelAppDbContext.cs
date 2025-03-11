using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.EF;

public class PanelAppDbContext: IdentityDbContext<IdentityUser>
{
    public DbSet<AccessCode> AccessCodes { get; set; }
    public DbSet<OrganizationAdmin> OrganizationAdmins { get; set; }
    public DbSet<Panel> Panels { get; set; }
    public DbSet<PanelPage> Pages { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Survey> Surveys { get; set; }
    public DbSet<Timeline> Timelines { get; set; }

    public DbSet<Meeting> Meetings { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<Vote> Votes { get; set; }
    public DbSet<VoteOption> VoteOptions { get; set; }

    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Invitation> Invitations { get; set; }
    public DbSet<Lottery> Lotteries { get; set; }
    public DbSet<Selection> Selections { get; set; }
    public DbSet<SelectionLottery> SelectionLotteries { get; set; }
    public DbSet<SpreadData> SpreadDatas { get; set; }

    public DbSet<Question> Questions { get; set; }
    public DbSet<Quiz> Quizs { get; set; }
    public DbSet<Suggestion> Suggestions { get; set; }

    public DbSet<Admin> Admins { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<PanelMember> PanelMembers { get; set; }
    public DbSet<PlanningGroupMember> PlanningGroupMembers { get; set; }
    public DbSet<User> Users { get; set; }
    
    public PanelAppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=PanelApp.db");
        }

        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public bool CreateDatabase(bool dropDatabase)
    {
        if (dropDatabase)
        {
            Database.EnsureDeleted();
        }

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

// nog doen
    }
}