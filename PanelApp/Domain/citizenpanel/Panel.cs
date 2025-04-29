using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class Panel : ITenanted
{
    public long Id { get; set; }
    public string Name { get; set; }
    
    public string Description { get; set; }
    public int Size { get; set; }
    public string Logo { get; set; }
    
    [Required]
    public Organization PanelManager { get; set; }
    // public User PanelManager { get; set; }
        
    
    //invitation
    public long InvitationAmount { get; set; }
    public ICollection<PanelMember> ReserveesList { get; set; }
    public LotteryCategory LotteryCategory { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Invitation> Invitations { get; set; }
    // public ICollection<SelectionLottery> SelectionLotteries { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public PanelPage PanelPage { get; set; }
    public long InvitationId { get; set; }
    public CitizenCharacteristic CitizenCharacteristic { get; set; }
    public string TenantId { get; set; }
}

public class PanelEntityTypeConfiguration : IEntityTypeConfiguration<Panel>
{
    public void Configure(EntityTypeBuilder<Panel> builder)
    {
        builder.HasKey(e => new { e.Id });

        // builder.Property(e => e.TenantId).IsRequired()
        //     .HasValueGenerator<TenantIdValueGenerator>()
        //     ;
        // builder.HasIndex(e => e.TenantId);
    }
}