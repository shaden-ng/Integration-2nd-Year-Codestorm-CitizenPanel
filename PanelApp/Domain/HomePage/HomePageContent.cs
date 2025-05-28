using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.HomePage;

public class HomePageContent
{
    [Key]
    public long Id { get; set; }
    [Required]
    [StringLength(100)]
    public string SectionTitle { get; set; }
    [Required]
    [StringLength(2000)]
    public string SectionContent { get; set; } 
    [Required]
    public string SectionKey { get; set; } 
    public string? ImagePath { get; set; } 
    public bool HasImage => !string.IsNullOrEmpty(ImagePath);
}