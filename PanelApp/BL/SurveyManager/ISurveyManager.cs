using PanelApp.BL.Domain.CitizenPanel;
namespace PanelApp.BL.SurveyManager;

public interface ISurveyManager
{
    Task<Survey> CreateSurveyAsync(long panelId, string title, string description);
    Survey GetSurveyById(long surveyId);
    IEnumerable<Survey> GetSurveysByPanelId(long panelId);
    IEnumerable<Survey> GetSurveysByOrganizationId(long organizationId);
    string GetGoogleFormUrl(long surveyId);
    string GetGoogleFormEditUrl(long surveyId);
    Survey UpdateSurveyGoogleFormDetails(long surveyId, string actualGoogleFormId); 
    Task ShareSurveyWithPanelMembersAsync(long surveyId);
    Task<Dictionary<string, List<string>>> GetSurveyResponses(long surveyId);
    Task<bool> HasPanelMemberCompletedSurvey(long surveyId, long panelMemberId);
    Task<bool> MarkSurveyAsCompletedByPanelMember(long surveyId, long panelMemberId);
    Survey UpdateSurveyCompletionStatus(long surveyId, bool isCompleted);
}
