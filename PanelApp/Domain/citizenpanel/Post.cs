using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.citizenpanel;

public class Post : ITenanted
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relationship with PanelPage
    public long PanelPageId { get; set; }
    public PanelPage PanelPage { get; set; }
    public string TenantId { get; set; }
}

public class PostEntityTypeConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.HasKey(e => new { e.Id });

        // builder.Property(e => e.TenantId).IsRequired()
        //     .HasValueGenerator<TenantIdValueGenerator>()
        //     ;
        // builder.HasIndex(e => e.TenantId);
    }
}