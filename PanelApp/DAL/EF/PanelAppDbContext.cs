using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.Util;
using File = PanelApp.BL.Domain.Meeting.File;
using Meeting = PanelApp.BL.Domain.Meeting.Meeting;

namespace PanelApp.DAL.EF;

public class PanelAppDbContext: IdentityDbContext<IdentityUser>
{
    public DbSet<HomePageContent> HomePageContents { get; set; }
    // public DbSet<AccessCode> AccessCodes { get; set; }
    public DbSet<AdminPlatform> AdminPlatform { get; set; }
    public DbSet<Panel> Panels { get; set; }
    public DbSet<PanelPage> PanelPages { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Survey> Surveys { get; set; }
    public DbSet<Timeline> Timelines { get; set; }

    public DbSet<Meeting> Meetings { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<Vote> Votes { get; set; }
    public DbSet<VoteOption> VoteOptions { get; set; }
    public DbSet<Chart> Charts{ get; set; }
    public DbSet<ChartDataItem> ChartDataItems { get; set; }

    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Invitation> Invitations { get; set; }
    public DbSet<Lottery> Lotteries { get; set; }

    public DbSet<Criteria> Criteria { get; set; }
    public DbSet<PanelCriteria> PanelCriteria { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Quiz> Quizzes { get; set; }
    public DbSet<AnswerOption> AnswerOptions { get; set; }
    public DbSet<AmbitionLevel> AmbitionLevels { get; set; }
    public DbSet<ProcessPhaseType> ProcessPhaseTypes { get; set; }
    public DbSet<ProcessPhase> ProcessPhaseDetails { get; set; }
    public DbSet<PolicyResource> PolicyResources { get; set; }
    public DbSet<PolicyResourceRule> PolicyResourceRules { get; set; }
    public DbSet<RuleCondition> RuleConditions { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<PanelMember> PanelMembers { get; set; }
    public DbSet<PlanningGroupMember> PlanningGroupMembers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<CitizenCharacteristic> Characteristics { get; set; }

    public DbSet<Period> Periods { get; set; }
    public DbSet<File> Files { get; set; }
    
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Content> Contents { get; set; }
    public DbSet<ProgressPost> ProgressPosts { get; set; }
    
    public PanelAppDbContext(DbContextOptions<PanelAppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=PanelAppDb.db");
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

         /*modelBuilder.Entity<Timeline>()
             .HasOne(timeline => timeline.PanelPage)
             .WithOne(panelpage => panelpage.Timeline)
             .HasForeignKey<Timeline>(timeline => timeline.Id)
             .IsRequired();*/

        modelBuilder.Entity<Panel>()
            .HasOne(p => p.PanelPage)
            .WithOne(pp => pp.Panel)  // PanelPage has one Panel
            .HasForeignKey<PanelPage>("PanelId");
        
        modelBuilder.Entity<PanelPage>()
            .Property(pp => pp.Status)
            .HasConversion<string>();
        
        // modelBuilder.Entity<PanelPage>()
        //     .Property(pp => pp.InformationType)
        //     .HasConversion<string>();
        
        modelBuilder.Entity<Post>()
            .HasOne(post => post.PanelPage)
            .WithMany(panelPage => panelPage.Posts) 
            .HasForeignKey(post => post.PanelPageId)
            .IsRequired();
        
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.OwnsOne(c => c.Name, name =>
            {
                name.Property(n => n.FirstName).HasColumnName("FirstName");
                name.Property(n => n.LastName).HasColumnName("LastName");
            });
        });
        modelBuilder.Entity<Timeline>()
            .HasOne(t => t.PanelPage)
            .WithOne(pp => pp.Timeline)
            .HasForeignKey<Timeline>(t => t.PanelPageId)
            .IsRequired();
        
        modelBuilder.Entity<Step>().OwnsOne(s => s.Period);

        // modelBuilder.Entity<PanelPage>()
        //     .HasOne(pp => pp.Meeting)
        //     .WithOne(m => m.PanelPage);
        
        
        // modelBuilder.Entity<Candidate>(entity =>
        // {
        //     entity.OwnsOne(c => c.Name, name =>
        //     {
        //         name.Property(n => n.FirstName).HasColumnName("FirstName");
        //         name.Property(n => n.LastName).HasColumnName("LastName");
        //     });
        //     entity.Property(c => c.Gender).HasConversion<string>();
        // });
        //
        // modelBuilder.Entity<Admin>(entity =>
        // {
        //     entity.OwnsOne(c => c.Name, name =>
        //     {
        //         name.Property(n => n.FirstName).HasColumnName("FirstName");
        //         name.Property(n => n.LastName).HasColumnName("LastName");
        //     });
        // });
        //
        // modelBuilder.Entity<PanelMember>(entity =>
        // {
        //     entity.OwnsOne(c => c.Name, name =>
        //     {
        //         name.Property(n => n.FirstName).HasColumnName("FirstName");
        //         name.Property(n => n.LastName).HasColumnName("LastName");
        //     });
        // });
        //
        // modelBuilder.Entity<PlanningGroupMember>(entity =>
        // {
        //     entity.OwnsOne(c => c.Name, name =>
        //     {
        //         name.Property(n => n.FirstName).HasColumnName("FirstName");
        //         name.Property(n => n.LastName).HasColumnName("LastName");
        //     });
        // });
        
        /*modelBuilder.Entity<Meeting>()
            .HasOne(meeting => meeting.Report)
            .WithOne(report => report.Meeting)
            .HasForeignKey<Meeting>(meeting => meeting.Id)
        .IsRequired();*/

        modelBuilder.Entity<Meeting>()
            .HasOne(meeting => meeting.Panel)
            .WithMany(panel => panel.Meetings);

        /*modelBuilder.Entity<Timeline>()
            .HasOne(timeline => timeline.Meeting)
            .WithOne(meeting => meeting.Timeline)
            .HasForeignKey<Timeline>(timeline => timeline.Id)

        .IsRequired();*/
        
            /*modelBuilder.Entity<Timeline>()
                .HasOne(timeline => timeline.Meeting)
                .WithOne(meeting => meeting.Timeline)
                .HasForeignKey<Timeline>(timeline => timeline.Id)
            .IsRequired();*/

            modelBuilder.Entity<Invitation>()
                .HasOne(invitation => invitation.Candidate)
                .WithMany(candidate => candidate.Invitations)
            // .HasForeignKey(invitation => invitation.CandidateId)
            .IsRequired();
        
        modelBuilder.Entity<Invitation>()
            .HasOne(invitation => invitation.Panel)
            .WithMany(panel => panel.Invitations)
            // .HasForeignKey(invitation => invitation.PanelId)
            .IsRequired();
        
        modelBuilder.Entity<Invitation>()
            .OwnsOne(i => i.Period);


        modelBuilder.Entity<Survey>()
            .HasOne(s => s.Panel)
            .WithMany(p => p.Surveys) 
            .HasForeignKey("PanelId")
            .IsRequired(); 
            
        modelBuilder.Entity<PanelMember>()
            .HasOne(pm => pm.Panel)
            .WithMany(p => p.Members) // A Panel has many PanelMembers
            .HasForeignKey(pm => pm.PanelId) // PanelMember has a PanelId foreign key
            .IsRequired();

            modelBuilder.Entity<AdminPlatform>()
                .HasMany(ap => ap.Organizations)
                .WithOne(org => org.AdminPlatform)
            // .HasForeignKey("adminId")  
            .IsRequired();

            // modelBuilder.Entity<Chart>()
            //     .HasOne(c => c.RecommendationResult)
            //     .WithOne(r => r.Chart)
            //     .HasForeignKey<Chart>(chart => chart.Id)
            //     .IsRequired();
            
        // modelBuilder.Entity<AdminPlatform>()
        //     .HasMany(ap => ap.Admins) 
        //     .WithOne(admin => admin.AdminPlatform)  
        //     // .HasForeignKey(AdminPlatform => admin.Id)  
        //     .IsRequired();

        modelBuilder.Entity<Admin>()
            .HasOne(a => a.AdminPlatform)
            .WithMany(ap => ap.Admins);
        
        modelBuilder.Entity<Recommendation>()
            .OwnsOne(r => r.Period);
        
        modelBuilder.Entity<Candidate>()
            .OwnsOne(c => c.Name);
        
        modelBuilder.Entity<Admin>()
            .OwnsOne(c => c.Name);

        /*modelBuilder.Entity<PanelMember>()
            .OwnsOne(c => c.Name);*/
        
        modelBuilder.Entity<PlanningGroupMember>()
            .OwnsOne(c => c.Name);
        
        // Configure Status to be stored as a string
        modelBuilder.Entity<Invitation>()
            .Property(i => i.Status)
            .HasConversion<string>();

        modelBuilder.Entity<CitizenCharacteristic>()
            .HasMany(ch => ch.Candidates)
            .WithMany(c => c.Characteristics);

        modelBuilder.Entity<Criteria>()
            .HasMany(c => c.CitizenCharacteristic)
            .WithOne(cc => cc.Criteria);

        // Configure relationships for AmbitionLevel, ProcessPhaseType, and ProcessPhaseDetail
        modelBuilder.Entity<AmbitionLevel>()
            .HasMany(al => al.PhaseDetails)
            .WithOne(pd => pd.AmbitionLevel)
            .HasForeignKey(pd => pd.AmbitionLevelId);

        modelBuilder.Entity<ProcessPhaseType>();

        modelBuilder.Entity<ProcessPhase>()
            .HasOne(pd => pd.ProcessPhaseType)
            .WithMany()
            .HasForeignKey(pd => pd.ProcessPhaseTypeId);

        modelBuilder.Entity<ProcessPhase>()
            .Property(pd => pd.EstimatedBudget)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<Question>()
            .HasOne(q => q.Quiz)
            .WithMany(q => q.Questions)
            .HasForeignKey(q => q.QuizId);

        // modelBuilder.Entity<OrganizationAdmin>()
        //     .OwnsOne(oa => oa.Period);
        // modelBuilder.Entity<OrganizationAdmin>().HasKey("adminId", "organizationId");

        //uitbreiden later...
    }
}