using System.Diagnostics;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.EF;

public class PanelAppDbContext(DbContextOptions<PanelAppDbContext> options,
    TenantContext tenantContext) : IdentityDbContext<User>(options)
    
{
    public DbSet<AccessCode> AccessCodes { get; set; }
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
    // public DbSet<Selection> Selections { get; set; }
    // public DbSet<SelectionLottery> SelectionLotteries { get; set; }
    // public DbSet<SpreadData> SpreadDatas { get; set; }
    public DbSet<CitizenCharacteristic> Selections { get; set; }
    // public DbSet<SelectionLottery> SelectionLotteries { get; set; }
    // public DbSet<SpreadData> SpreadDatas { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Quiz> Quizs { get; set; }
    public DbSet<Suggestion> Suggestions { get; set; }

    public DbSet<Admin> Admins { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<PanelMember> PanelMembers { get; set; }
    public DbSet<PlanningGroupMember> PlanningGroupMembers { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=PanelAppDb.db");
        }

        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // In your tenantedModels definition, include all related entities
        var tenantedModels = modelBuilder.Model.GetEntityTypes()
            .Where(entity => typeof(ITenanted).IsAssignableFrom(entity.ClrType) ||
                             entity.ClrType == typeof(Panel) || 
                             entity.ClrType == typeof(PanelPage) ||
                             entity.ClrType == typeof(Post) ||
                             entity.ClrType == typeof(Invitation));

        foreach (var tenantedModel in tenantedModels)
        {
            modelBuilder.Entity(tenantedModel.ClrType)
                .HasQueryFilter<ITenanted>(e => e.TenantId == TenantId)
                .HasIndex(nameof(ITenanted.TenantId))
                ;
            modelBuilder.Entity(tenantedModel.ClrType)
                .Property(nameof(ITenanted.TenantId))
                .IsRequired()
                .HasValueGenerator<TenantIdValueGenerator>()
                ;
        }
    
    // modelBuilder.Entity<OrganizationAdmin>()
        //     .Property<long>("adminId");
        // modelBuilder.Entity<OrganizationAdmin>()
        //     .Property<long>("organizationId");

        // modelBuilder.Entity<Timeline>()
        //     .HasOne(timeline => timeline.PanelPage)
        //     .WithOne(panelpage => panelpage.Timeline)
        //     .HasForeignKey<Timeline>(timeline => timeline.Id)
        //     .IsRequired();

        modelBuilder.Entity<Panel>()
            .HasOne(p => p.PanelPage)
            .WithOne(pp => pp.Panel)   // PanelPage has one Panel
            .HasForeignKey<PanelPage>(pp => pp.PanelId);
        
        modelBuilder.Entity<PanelPage>()
            .Property(pp => pp.Status)
            .HasConversion<string>();
        
        modelBuilder.Entity<PanelPage>()
            .Property(pp => pp.InformationType)
            .HasConversion<string>();
        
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
            entity.Property(c => c.Gender).HasConversion<string>();
        });
        
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.OwnsOne(c => c.Name, name =>
            {
                name.Property(n => n.FirstName).HasColumnName("FirstName");
                name.Property(n => n.LastName).HasColumnName("LastName");
            });
        });
        
        modelBuilder.Entity<PanelMember>(entity =>
        {
            entity.OwnsOne(c => c.Name, name =>
            {
                name.Property(n => n.FirstName).HasColumnName("FirstName");
                name.Property(n => n.LastName).HasColumnName("LastName");
            });
        });
        
        modelBuilder.Entity<PlanningGroupMember>(entity =>
        {
            entity.OwnsOne(c => c.Name, name =>
            {
                name.Property(n => n.FirstName).HasColumnName("FirstName");
                name.Property(n => n.LastName).HasColumnName("LastName");
            });
        });
        
        modelBuilder.Entity<Meeting>()
            .HasOne(meeting => meeting.Report)
            .WithOne(report => report.Meeting)
            .HasForeignKey<Meeting>(meeting => meeting.Id)
        .IsRequired();

        modelBuilder.Entity<Timeline>()
            .HasOne(timeline => timeline.Meeting)
            .WithOne(meeting => meeting.Timeline)
            .HasForeignKey<Timeline>(timeline => timeline.Id)
        .IsRequired();
            // modelBuilder.Entity<Meeting>()
            //     .HasOne(meeting => meeting.Report)
            //     .WithOne(report => report.Meeting)
            //     .HasForeignKey<Meeting>(meeting => meeting.Id)
            // .IsRequired();
            
            modelBuilder.Entity<Timeline>()
                .HasOne(timeline => timeline.Meeting)
                .WithOne(meeting => meeting.Timeline)
                .HasForeignKey<Timeline>(timeline => timeline.Id)
            .IsRequired();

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

        modelBuilder.Entity<Quiz>()
            .HasOne(quiz => quiz.Suggestion)
            .WithOne(suggestion => suggestion.Quiz)
            .HasForeignKey<Quiz>(quiz => quiz.Id)
            .IsRequired();

            modelBuilder.Entity<PanelMember>()
                .HasOne(panelMember => panelMember.Survey)
                .WithMany(survey => survey.PanelMembers)
            // .HasForeignKey(panelMember => panelMember.SurveyId)  
            .IsRequired();

            modelBuilder.Entity<AdminPlatform>()
                .HasMany(ap => ap.Organizations)
                .WithOne(org => org.AdminPlatform)
            // .HasForeignKey("adminId")  
            .IsRequired();

            // modelBuilder.Entity<Chart>()
            //     .HasOne(c => c.Recommendation)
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
    
    public string TenantId => tenantContext.Tenant.Id;
}

public static class QueryFilterExtensions
{
    public static EntityTypeBuilder HasQueryFilter<TInterface>(this EntityTypeBuilder entityTypeBuilder,
        Expression<Func<TInterface, bool>> filterExpression)
    {
        var param = Expression.Parameter(entityTypeBuilder.Metadata.ClrType);
        var body = ReplacingExpressionVisitor.Replace(filterExpression.Parameters.Single(), param,
            filterExpression.Body);

        var lambdaExpression = Expression.Lambda(body, param);

        return entityTypeBuilder.HasQueryFilter(lambdaExpression);
    }
}

public class TenantIdValueGenerator : ValueGenerator<string>
{
    public override string Next(EntityEntry entry)
    {
        if (entry is { Entity: ITenanted, Context: PanelAppDbContext appDbContext })
        {
            return appDbContext.TenantId;
        }

        throw new InvalidOperationException("Could not generate a new TenantId");
    }

    public override bool GeneratesTemporaryValues { get; }
        = false;
}