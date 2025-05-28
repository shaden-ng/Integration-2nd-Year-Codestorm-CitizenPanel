using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.HomePage;

public class HomePageContent
{
    [Key]
    public long Id { get; set; }
    [Required]
    [StringLength(500)]
    public string SectionTitle { get; set; } // e.g., "What is a Citizen Panel?"

    [Required]
    [StringLength(2000)]
    public string SectionContent { get; set; } 
    [Required]
    public string SectionKey { get; set; } 
    public string? ImagePath { get; set; } 
    public bool HasImage => !string.IsNullOrEmpty(ImagePath);
}