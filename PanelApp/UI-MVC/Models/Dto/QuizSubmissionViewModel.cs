using PanelApp.BL.Domain.suggestion;

namespace PanelApp.UI.Web.Models.Dto;

public class QuizSubmissionViewModel
{
    public List<int> AnswerScores { get; set; } = new List<int>();
}