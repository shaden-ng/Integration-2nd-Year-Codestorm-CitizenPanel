using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.HomePage;

public class HomePageContent
{
    [Key]
    public long Id { get; set; }

    [Required]
    [StringLength(100)]
    public string SectionTitle { get; set; } // e.g., "What is a Citizen Panel?"

    [Required]
    [StringLength(2000)]
    public string SectionContent { get; set; } // The content of the section.

    [Required]
    public string SectionKey { get; set; } // e.g., "WhatIsCitizenPanel", "ParticipateNow".
}