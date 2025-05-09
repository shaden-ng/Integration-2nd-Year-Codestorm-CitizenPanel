using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI_MVC.Models
{
    public class QuizResultViewModel
    {
        public Suggestion Suggestion { get; set; }
        public IEnumerable<AnswerOption> Answers { get; set; }
    }
}