using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.UI.Web.Models.ViewModels;

public class SurveyListViewModel
{
    public IEnumerable<Survey> Surveys { get; set; }
    public long PanelId { get; set; }
    public string PanelName { get; set; }
}

public class CreateSurveyViewModel
{
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
    public string Description { get; set; }
}

public class SurveyDetailsViewModel
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string GoogleFormUrl { get; set; }
    public string GoogleFormEditUrl { get; set; }
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    public string OrganizationName { get; set; }
    public bool IsCompleted { get; set; }
}

public class SurveyResponsesViewModel
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    public Dictionary<string, List<string>> Responses { get; set; }
}
