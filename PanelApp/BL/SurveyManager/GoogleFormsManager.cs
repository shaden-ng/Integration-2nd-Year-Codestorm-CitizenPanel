using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Forms.v1;
using Google.Apis.Forms.v1.Data;
using Google.Apis.Services;
using File = System.IO.File;

namespace PanelApp.BL.SurveyManager;

public class GoogleFormsManager : IGoogleFormsManager
{
    private readonly ILogger<GoogleFormsManager> _logger;
    private readonly IConfiguration _configuration;
    private readonly FormsService _formsService;
    private GoogleCredential _credential;

    public GoogleFormsManager(ILogger<GoogleFormsManager> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _formsService = InitializeFormsService();
    }

    private FormsService InitializeFormsService()
    {
        try
        {
              string keyPath = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");

if (string.IsNullOrEmpty(keyPath))
{
    keyPath = _configuration["GoogleCloud:ServiceAccountKeyPath"];
}
/*
            //string keyPath = _configuration["GoogleCloud:ServiceAccountKeyPath"];
            if (string.IsNullOrEmpty(keyPath))
            {
                _logger.LogError("Google Cloud Service Account Key Path is not configured in appsettings.json (GoogleCloud:ServiceAccountKeyPath).");
                throw new InvalidOperationException("Service account key path not configured.");
            }
*/
            if (!File.Exists(keyPath))
            {
                string solutionBasePath = AppContext.BaseDirectory.Substring(0, AppContext.BaseDirectory.IndexOf("BL\\\\bin", StringComparison.Ordinal));
                string potentialPath = Path.Combine(solutionBasePath, "UI-MVC", keyPath);
                if(File.Exists(potentialPath))
                {
                    keyPath = potentialPath;
                }
                else 
                {
                    _logger.LogError($"Service account key file not found at configured path: {keyPath} or potential path: {potentialPath}");
                    throw new FileNotFoundException("Service account key file not found.", keyPath);
                }
            }


            _credential = GoogleCredential.FromFile(keyPath)
                .CreateScoped(FormsService.Scope.FormsBody, DriveService.Scope.Drive);

            return new FormsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = _credential,
                ApplicationName = "PanelApp Survey Service"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing Google Forms Service.");
            throw;
        }
    }

    public async Task<(string formUrl, string formId, string editUrl)> CreateGoogleFormAsync(string title, string description)
    {
        if (_formsService == null)
        {
            _logger.LogError("Google Forms Service is not initialized.");
            throw new InvalidOperationException("Google Forms Service could not be initialized.");
        }

        try
        {
            Form form = new Form
            {
                Info = new Info
                {
                    Title = title,
                    DocumentTitle = title
                }
            };
            
            Form createdForm = await _formsService.Forms.Create(form).ExecuteAsync();
            
            var driveService = new DriveService(new BaseClientService.Initializer
            {
                HttpClientInitializer = _credential,
                ApplicationName = "PanelApp Survey Service"
            });

            var teamEmails = new[]
            {
                "said.khalaf@student.kdg.be",
                "anass.elhamdaoui@student.kdg.be",
                "ka.leung@student.kdg.be",
                "mark.ng@student.kdg.be",
                "jori.roos@student.kdg.be"
            };

            foreach (var email in teamEmails)
            {
                var permission = new Permission
                {
                    Type = "user",
                    Role = "writer",
                    EmailAddress = email
                };

                await driveService.Permissions.Create(permission, createdForm.FormId)
                    .ExecuteAsync();

                _logger.LogInformation($"Editor rights granted to {email} for form ID {createdForm.FormId}");
            }
            _logger.LogInformation($"Successfully created Google Form with ID: {createdForm.FormId}");
            
            if (!string.IsNullOrEmpty(description))
            {
                BatchUpdateFormRequest updateRequest = new BatchUpdateFormRequest
                {
                    Requests = new List<Request>
                    {
                        new Request
                        {
                            UpdateFormInfo = new UpdateFormInfoRequest
                            {
                                Info = new Info { Description = description },
                                UpdateMask = "description"
                            }
                        }
                    }
                };
                await _formsService.Forms.BatchUpdate(updateRequest, createdForm.FormId).ExecuteAsync();
                _logger.LogInformation($"Successfully updated description for Google Form ID: {createdForm.FormId}");
            }


            string responderUri = createdForm.ResponderUri;
            string formEditUrl = $"https://docs.google.com/forms/d/{createdForm.FormId}/edit";

            return (responderUri, createdForm.FormId, formEditUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Google Form via API for title: {Title}", title);
            throw new ApplicationException($"Failed to create Google Form titled '{title}'. Please check logs and API configuration.", ex);
        }
    }

    public async Task<Dictionary<string, List<string>>> GetFormResponses(string formId)
    {
        if (_formsService == null)
        {
            _logger.LogError("Google Forms Service is not initialized.");
            throw new InvalidOperationException("Google Forms Service could not be initialized.");
        }
        if (string.IsNullOrEmpty(formId))
        {
            _logger.LogError("Form ID is null or empty in GetFormResponses.");
            throw new ArgumentNullException(nameof(formId));
        }

        try
        {
            _logger.LogInformation($"Attempting to get responses for form ID {formId}");
            
            Form formDefinition = await _formsService.Forms.Get(formId).ExecuteAsync();
            var questionIdToTitle = new Dictionary<string, string>();
            if (formDefinition.Items != null)
            {
                foreach (var item in formDefinition.Items)
                {
                    if (item.QuestionItem?.Question != null && !string.IsNullOrEmpty(item.QuestionItem.Question.QuestionId))
                    {
                        questionIdToTitle[item.QuestionItem.Question.QuestionId] = item.Title ?? item.QuestionItem.Question.QuestionId;
                    }
                }
            }

            ListFormResponsesResponse responsesResponse = await _formsService.Forms.Responses.List(formId).ExecuteAsync();
            var parsedResponses = new Dictionary<string, List<string>>();

            if (responsesResponse.Responses != null)
            {
                foreach (var formResponse in responsesResponse.Responses)
                {
                    if (formResponse.Answers == null) continue;

                    foreach (var answerEntry in formResponse.Answers)
                    {
                        string questionId = answerEntry.Key;
                        Answer answerObject = answerEntry.Value;

                        string questionTitle = questionIdToTitle.TryGetValue(questionId, out var title) ? title : questionId;

                        if (!parsedResponses.ContainsKey(questionTitle))
                        {
                            parsedResponses[questionTitle] = new List<string>();
                        }

                        if (answerObject.TextAnswers?.Answers != null)
                        {
                            foreach (var textAnswer in answerObject.TextAnswers.Answers)
                            {
                                parsedResponses[questionTitle].Add(textAnswer.Value);
                            }
                        }
                    }
                }
            }
            _logger.LogInformation($"Successfully retrieved and parsed {responsesResponse.Responses?.Count ?? 0} responses for form ID {formId}");
            return parsedResponses;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting or parsing responses for form ID {formId}");
            throw new ApplicationException($"Failed to get responses for form ID '{formId}'.", ex);
        }
    }
    public async Task<bool> HasPanelMemberCompletedForm(string formId, string panelMemberEmail)
    {
        _logger.LogWarning($"Method HasPanelMemberCompletedForm is using simulated logic for formId {formId} and email {panelMemberEmail}.");
        await Task.Delay(100);
        return new Random().Next(0, 2) == 1; 
    }

    public async Task<bool> MarkPanelMemberCompletedForm(string formId, string panelMemberEmail)
    {
        _logger.LogWarning($"Method MarkPanelMemberCompletedForm is using simulated logic for formId {formId} and email {panelMemberEmail}.");
        await Task.Delay(100);
        return true;
    }
}
