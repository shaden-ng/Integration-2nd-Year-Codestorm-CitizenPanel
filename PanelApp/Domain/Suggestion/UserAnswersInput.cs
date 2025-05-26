namespace PanelApp.BL.Domain.Suggestion
{
    public class UserAnswersInput
    {
        public long QuestionId { get; set; }
        public string AnswerValue { get; set; } = string.Empty;
    }
}
