using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.PanelManager;
using PanelApp.BL.UserManager;
using PanelApp.DAL.SurveyRepository;

namespace PanelApp.BL.SurveyManager;

public class SurveyManager : ISurveyManager
{
    private readonly ILogger<SurveyManager> _logger;
    private readonly ISurveyRepository _surveyRepository;
    private readonly IGoogleFormsService _googleFormsService;
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;

    public SurveyManager(
        ILogger<SurveyManager> logger,
        ISurveyRepository surveyRepository,
        IGoogleFormsService googleFormsService,
        IPanelManager panelManager,
        IUserManager userManager)
    {
        _logger = logger;
        _surveyRepository = surveyRepository;
        _googleFormsService = googleFormsService;
        _panelManager = panelManager;
        _userManager = userManager;
    }

    public async Task<Survey> CreateSurveyAsync(long panelId, string title, string description)
    {
        var panel = _panelManager.GetPanel(panelId);
        if (panel == null)
        {
            throw new ArgumentException($"Panel with ID {panelId} does not exist", nameof(panelId));
        }

        // Create the Google Form
        var (formUrl, formId, editUrl) = await _googleFormsService.CreateGoogleFormAsync(title, description);

        // Create the survey
        var survey = new Survey
        {
            Panel = panel,
            Organization = panel.PanelManager,
            Title = title,
            Description = description,
            GoogleFormUrl = formUrl,
            GoogleFormId = formId,
            GoogleFormEditUrl = editUrl,
            IsCompleted = false,
            PanelMembers = new List<PanelMember>()
        };

        // Save the survey
        _surveyRepository.Create(survey);

        _logger.LogInformation($"Created survey with ID {survey.Id} for panel {panelId}");

        return survey;
    }

    public Survey GetSurveyById(long surveyId)
    {
        return _surveyRepository.GetById(surveyId);
    }

    public IEnumerable<Survey> GetSurveysByPanelId(long panelId)
    {
        return _surveyRepository.GetByPanelId(panelId);
    }

    public IEnumerable<Survey> GetSurveysByOrganizationId(long organizationId)
    {
        return _surveyRepository.GetByOrganizationId(organizationId);
    }

    public string GetGoogleFormUrl(long surveyId)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        return survey.GoogleFormUrl;
    }

    public string GetGoogleFormEditUrl(long surveyId)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        return survey.GoogleFormEditUrl;
    }

    public async Task<Dictionary<string, List<string>>> GetSurveyResponses(long surveyId)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        return await _googleFormsService.GetFormResponses(survey.GoogleFormId);
    }

    public async Task<bool> HasPanelMemberCompletedSurvey(long surveyId, long panelMemberId)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        // Find the panel member in the panel's member list
        var panel = survey.Panel;
        var panelMember = panel.ReserveesList?.FirstOrDefault(pm => pm.Id == panelMemberId);
        
        if (panelMember == null)
        {
            throw new ArgumentException($"Panel member with ID {panelMemberId} does not exist in panel {panel.Id}", nameof(panelMemberId));
        }

        return await _googleFormsService.HasPanelMemberCompletedForm(survey.GoogleFormId, panelMember.Email);
    }

    public async Task<bool> MarkSurveyAsCompletedByPanelMember(long surveyId, long panelMemberId)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        // Find the panel member in the panel's member list
        var panel = survey.Panel;
        var panelMember = panel.ReserveesList?.FirstOrDefault(pm => pm.Id == panelMemberId);
        
        if (panelMember == null)
        {
            throw new ArgumentException($"Panel member with ID {panelMemberId} does not exist in panel {panel.Id}", nameof(panelMemberId));
        }

        // Mark the survey as completed by the panel member
        return await _googleFormsService.MarkPanelMemberCompletedForm(survey.GoogleFormId, panelMember.Email);
    }

    public Survey UpdateSurveyCompletionStatus(long surveyId, bool isCompleted)
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        survey.IsCompleted = isCompleted;
        _surveyRepository.Update(survey);
        
        _logger.LogInformation($"Updated survey completion status to {isCompleted} for survey ID {surveyId}");
        
        return survey;
    }

    // Made synchronous as repository calls are currently synchronous
    public Survey UpdateSurveyGoogleFormDetails(long surveyId, string actualGoogleFormId) 
    {
        var survey = _surveyRepository.GetById(surveyId);
        if (survey == null)
        {
            _logger.LogError($"Survey with ID {surveyId} not found for updating Google Form details.");
            throw new ArgumentException($"Survey with ID {surveyId} does not exist", nameof(surveyId));
        }

        survey.GoogleFormId = actualGoogleFormId;
        survey.GoogleFormUrl = $"https://docs.google.com/forms/d/{actualGoogleFormId}/viewform";
        survey.GoogleFormEditUrl = $"https://docs.google.com/forms/d/{actualGoogleFormId}/edit";

        _surveyRepository.Update(survey);
        _logger.LogInformation($"Updated Google Form details for survey ID {surveyId} with actual Form ID {actualGoogleFormId}.");
        return survey;
    }

    public async Task ShareSurveyWithPanelMembersAsync(long surveyId)
    {
        var survey = _surveyRepository.GetById(surveyId); 
        if (survey == null)
        {
            _logger.LogError($"Survey with ID {surveyId} not found for sharing.");
            throw new ArgumentException($"Survey with ID {surveyId} does not exist.", nameof(surveyId));
        }

        if (survey.Panel == null)
        {
            _logger.LogError($"Survey with ID {surveyId} is not associated with any panel.");
            throw new InvalidOperationException($"Survey {surveyId} has no associated panel.");
        }
        
        var panelMembers = survey.Panel.ReserveesList;
        if (panelMembers == null || !panelMembers.Any())
        {
            _logger.LogInformation($"No panel members found for panel {survey.Panel.Id} associated with survey {surveyId}.");
            return;
        }

        if (string.IsNullOrEmpty(survey.GoogleFormUrl))
        {
            _logger.LogError($"Survey {surveyId} does not have a GoogleFormUrl set. Cannot share.");
            throw new InvalidOperationException($"GoogleFormUrl is not set for survey {surveyId}.");
        }

        foreach (var member in panelMembers)
        {
            if (!string.IsNullOrEmpty(member.Email))
            {
                string subject = $"New Survey Available: {survey.Title}";
                string body = $"<p>Dear {member.Name?.FirstName ?? "Panel Member"},</p>"
                            + $"<p>A new survey titled \"{survey.Title}\" is available for you to complete.</p>"
                            + $"<p>Description: {survey.Description}</p>"
                            + $"<p>Please click the link below to access the survey:</p>"
                            + $"<p><a href=\"{survey.GoogleFormUrl}\">{survey.GoogleFormUrl}</a></p>"
                            + "<p>Thank you for your participation!</p>";

                // TODO: Replace with actual EmailManager call once its interface is updated
                // await _emailManager.SendEmailAsync(member.Email, subject, body);
                _logger.LogInformation($"Simulated sending survey email to {member.Email} for survey {survey.Id} with URL {survey.GoogleFormUrl}");
            }
            else
            {
                _logger.LogWarning($"Panel member with ID {member.Id} in panel {survey.Panel.Id} has no email address.");
            }
        }
        await Task.CompletedTask; 
    }
}
