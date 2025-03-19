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
    
    public PanelAppDbContext(DbContextOptions<PanelAppDbContext> options) : base(options)
    {
    }
    public override int SaveChanges()
    {
        ConvertDateTimesToUtc();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ConvertDateTimesToUtc();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ConvertDateTimesToUtc()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.ClrType == typeof(DateTime))
                    {
                        if (property.CurrentValue is DateTime dateTime && dateTime.Kind == DateTimeKind.Unspecified)
                        {
                            // Alleen naar UTC omzetten als de database PostgreSQL is
                            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
                            {
                                property.CurrentValue = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                            }
                            
                        }
                    }
                }
            }
        }
    }
    
    
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=PanelApp.sqlite");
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
        
        // modelBuilder.Entity<OrganizationAdmin>()
        //     .Property<long>("adminId");
        // modelBuilder.Entity<OrganizationAdmin>()
        //     .Property<long>("organizationId");

        modelBuilder.Entity<Timeline>()
            .HasOne(timeline => timeline.PanelPage)
            .WithOne(panelpage => panelpage.Timeline)
            .HasForeignKey<Timeline>(timeline => timeline.PanelPageId)
            .IsRequired();
        
        modelBuilder.Entity<Meeting>()
            .HasOne(meeting => meeting.Report)
            .WithOne(report => report.Meeting)
            .HasForeignKey<Meeting>(meeting => meeting.ReportId)
            .IsRequired();
        
        modelBuilder.Entity<Meeting>()
            .HasOne(meeting => meeting.Timeline)
            .WithOne(timeline => timeline.Meeting)
            .HasForeignKey<Meeting>(meeting => meeting.TimelineId)
            .IsRequired();
        
        modelBuilder.Entity<Invitation>()
            .HasOne(invitation => invitation.Candidate)
            .WithMany(candidate => candidate.Invitations)
            .HasForeignKey(invitation => invitation.CandidateId)
            .IsRequired();
        
        modelBuilder.Entity<Invitation>()
            .HasOne(invitation => invitation.Panel)
            .WithMany(panel => panel.Invitations)
            .HasForeignKey(invitation => invitation.PanelId)
            .IsRequired();
        
        modelBuilder.Entity<Invitation>()
            .OwnsOne(i => i.Period);

        modelBuilder.Entity<Suggestion>()
            .HasOne(suggestion => suggestion.Quiz)
            .WithOne(quiz => quiz.Suggestion)
            .HasForeignKey<Suggestion>(suggestion => suggestion.QuizId)
            .IsRequired();

        modelBuilder.Entity<PanelMember>()
            .HasOne(panelMember => panelMember.Survey)  
            .WithMany(survey => survey.PanelMembers)  
            .HasForeignKey(panelMember => panelMember.SurveyId)  
            .IsRequired();
        
        modelBuilder.Entity<OrganizationAdmin>()
            .HasMany(organisationAdmin => organisationAdmin.Organizations)
            .WithOne(organization => organization.OrganizationAdmin)  
            .HasForeignKey("organizationId")  
            .IsRequired();
            
        modelBuilder.Entity<OrganizationAdmin>()
            .HasMany(organisationAdmin => organisationAdmin.Admins) 
            .WithOne(admin => admin.OrganizationAdmin)  
            .HasForeignKey("adminId")  
            .IsRequired();

        modelBuilder.Entity<AccessCode>()
            .OwnsOne(ac => ac.Period);
        
        // Configure Status to be stored as a string
        modelBuilder.Entity<Invitation>()
            .Property(i => i.Status)
            .HasConversion<string>();

        // modelBuilder.Entity<OrganizationAdmin>()
        //     .OwnsOne(oa => oa.Period);
        // modelBuilder.Entity<OrganizationAdmin>().HasKey("adminId", "organizationId");
        
        //uitbreiden later...
    }
}