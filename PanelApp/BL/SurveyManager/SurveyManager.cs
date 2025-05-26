using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.EmailManager;
using PanelApp.BL.PanelManager;
using PanelApp.BL.UserManager;
using PanelApp.DAL.SurveyRepository;

namespace PanelApp.BL.SurveyManager;

public class SurveyManager : ISurveyManager
{
    private readonly ILogger<SurveyManager> _logger;
    private readonly ISurveyRepository _surveyRepository;
    private readonly IGoogleFormsManager _googleFormsManager;
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;
    private readonly IEmailManager _emailManager;

    public SurveyManager(
        ILogger<SurveyManager> logger,
        ISurveyRepository surveyRepository,
        IGoogleFormsManager googleFormsManager,
        IPanelManager panelManager,
        IUserManager userManager,
        IEmailManager emailManager)
    {
        _logger = logger;
        _surveyRepository = surveyRepository;
        _googleFormsManager = googleFormsManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _emailManager = emailManager;
    }

    public async Task<Survey> CreateSurveyAsync(long panelId, string title, string description)
    {
        var panel = _panelManager.GetPanel(panelId);
        if (panel == null)
        {
            throw new ArgumentException($"Panel with ID {panelId} does not exist", nameof(panelId));
        }

        // Create the Google Form
        var (formUrl, formId, editUrl) = await _googleFormsManager.CreateGoogleFormAsync(title, description);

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
            IsCompleted = false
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

        return await _googleFormsManager.GetFormResponses(survey.GoogleFormId);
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
        var panelMember = panel.Members?.FirstOrDefault(pm => pm.Id == panelMemberId);
        
        if (panelMember == null)
        {
            throw new ArgumentException($"Panel member with ID {panelMemberId} does not exist in panel {panel.Id}", nameof(panelMemberId));
        }

        return await _googleFormsManager.HasPanelMemberCompletedForm(survey.GoogleFormId, panelMember.Email);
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
        var panelMember = panel.Members?.FirstOrDefault(pm => pm.Id == panelMemberId);
        
        if (panelMember == null)
        {
            throw new ArgumentException($"Panel member with ID {panelMemberId} does not exist in panel {panel.Id}", nameof(panelMemberId));
        }

        // Mark the survey as completed by the panel member
        return await _googleFormsManager.MarkPanelMemberCompletedForm(survey.GoogleFormId, panelMember.Email);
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
            throw new InvalidOperationException($"Survey {surveyId} is not linked to a panel or panel data is missing.");
        }
        
        var panelMembers = survey.Panel.Members;

        if (panelMembers == null || panelMembers.Count == 0)
        {
            _logger.LogWarning($"No panel members found for panel ID {survey.Panel.Id} associated with survey {surveyId}.");
            return; // No members to send emails to
        }

        foreach (var member in panelMembers)
        {
            if (string.IsNullOrWhiteSpace(member.Email))
            {
                _logger.LogWarning($"Panel member with ID {member.Id} has no email address. Skipping.");
                continue;
            }

            var subject = $"Nieuwe Enquête Beschikbaar: {survey.Title}";
            var body = $"Beste {member.Name.FirstName ?? "lid"},<br><br>"
                     + $"Er is een nieuwe enquête beschikbaar: \"{survey.Title}\".<br>"
                     + $"Beschrijving: {survey.Description}<br><br>"
                     + $"U kunt deelnemen via de volgende link: <a href=\"{survey.GoogleFormUrl}\">{survey.GoogleFormUrl}</a><br><br>"
                     + "Bedankt voor uw deelname!<br><br>Met vriendelijke groeten,<br>Het PanelApp Team";

            try
            {
                await _emailManager.SendEmailAsync(member.Email, subject, body); // Changed
                _logger.LogInformation($"Successfully sent survey email to {member.Email} for survey {survey.Id}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send survey email to {member.Email} for survey {survey.Id}.");
                // Optionally, collect failures to report or retry
            }
        }

        _logger.LogInformation($"Finished attempting to share survey {surveyId} with panel members of panel {survey.Panel.Id}.");
    }
}
