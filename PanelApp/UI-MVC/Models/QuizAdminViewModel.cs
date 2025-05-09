using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class QuestionAdminViewModel
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; }
    
    [Required(ErrorMessage = "Correct answer is required")]
    public string CorrectAnswer { get; set; }
    
    public List<AnswerOptionViewModel> Options { get; set; } = new();
}

public class AnswerOptionViewModel
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; }
    
    [Required(ErrorMessage = "Weight is required")]
    [Range(0, 100, ErrorMessage = "Weight must be between 0 and 100")]
    public int Weight { get; set; }
}

public class QuestionListViewModel
{
    public IEnumerable<Question> Questions { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }
}