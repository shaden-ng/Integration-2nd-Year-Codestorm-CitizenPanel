using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation : IValidatableObject, ITenanted
{
    public long Id { get; set; }
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public byte[] QrCode { get; set; }
    public Period Period { get; set; }
    public Status Status { get; set; }

    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    
    public bool IsValid()
    {
        return Status == Status.ACTIVE && Period != null && Period.EndDate > DateTime.UtcNow;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();

        // Validate StartDate and EndDate
        if (Period != null)
        {
            if (Period.StartDate < DateTime.Today)
            {
                results.Add(new ValidationResult("Start date cannot be in the past.",
                    [nameof(Period.StartDate)]));
            }

            if (Period.EndDate < DateTime.Today)
            {
                results.Add(new ValidationResult("End date cannot be in the past.",
                    [nameof(Period.EndDate)]));
            }

            if (Period.StartDate >= Period.EndDate)
            {
                results.Add(new ValidationResult("Start date must be before the end date.", 
                    [nameof(Period.StartDate), nameof(Period.EndDate)]));
            }
        }
        else
        {
            results.Add(new ValidationResult("Period is required.",
                [nameof(Period)]));
        }

        return results;
    }

    public string TenantId { get; set; }
}

public class InvitationEntityTypeConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.HasKey(e => new { e.Id });

        // builder.Property(e => e.TenantId).IsRequired()
        //     .HasValueGenerator<TenantIdValueGenerator>()
        //     ;
        // builder.HasIndex(e => e.TenantId);
    }
}