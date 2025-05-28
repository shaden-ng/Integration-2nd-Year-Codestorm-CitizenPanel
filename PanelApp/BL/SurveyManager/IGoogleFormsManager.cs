namespace PanelApp.BL.SurveyManager;

public interface IGoogleFormsManager
{
    Task<(string formUrl, string formId, string editUrl)> CreateGoogleFormAsync(string title, string description);
    Task<Dictionary<string, List<string>>> GetFormResponses(string formId);
    Task<bool> HasPanelMemberCompletedForm(string formId, string panelMemberEmail);
    Task<bool> MarkPanelMemberCompletedForm(string formId, string panelMemberEmail);
}
