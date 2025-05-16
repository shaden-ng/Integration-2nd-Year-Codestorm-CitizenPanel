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
    
    // Image path property
    public string? ImagePath { get; set; } // Nullable as not all sections may have images
    
    // Field to track if there is an associated image
    public bool HasImage => !string.IsNullOrEmpty(ImagePath);
}