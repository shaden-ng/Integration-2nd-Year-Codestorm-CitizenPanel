// using PanelApp.BL.Domain.Suggestion;
//
// namespace PanelApp.UI.Web.Models;
//
// public class QuestionViewModel
// {
//     public string SecurityCode { get; set; }
//     public long PanelId { get; set; }
//     public string PanelName { get; set; }
//     public List<Question> Questions { get; set; }
//     public Dictionary<long, string> Answers { get; set; } = new Dictionary<long, string>();
//     
//     // Additional properties for question types
//     public bool HasMultipleChoiceQuestions => 
//         Questions?.Any(q => q.Options?.Any() ?? false) ?? false;
//     public bool HasTextQuestions => 
//         Questions?.Any(q => q.Options == null || !q.Options.Any()) ?? false;
// }