using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class PanelPage : ITenanted
{
    public long Id { get; set; }
    public InformationType InformationType { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    // public ICollection<Report> Report { get; set; }
    
    // Relationship with Post
    public ICollection<Post> Posts { get; set; }
    public Panel Panel { get; set; }
    // Foreign key
    public long PanelId { get; set; }
    public string TenantId { get; set; }
}

public class PanelPageEntityTypeConfiguration : IEntityTypeConfiguration<PanelPage>
{
    public void Configure(EntityTypeBuilder<PanelPage> builder)
    {
        builder.HasKey(e => new { e.Id });

        // builder.Property(e => e.TenantId).IsRequired()
        //     .HasValueGenerator<TenantIdValueGenerator>()
        //     ;
        // builder.HasIndex(e => e.TenantId);
    }
}