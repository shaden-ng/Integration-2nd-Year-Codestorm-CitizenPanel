using Microsoft.AspNetCore.Http;
using PanelApp.BL.Domain.HomePage;

namespace PanelApp.UI.Web.Models;

public class EditHomeContentViewModel
{
    public List<HomePageContent> HomePageContents { get; set; } = new List<HomePageContent>();
    
    public Dictionary<string, IFormFile> SectionImages { get; set; } 
        = new Dictionary<string, IFormFile>();
}