using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
using PanelApp.DAL.MeetingRepository;

using PanelApp.DAL.PanelRepository;
using File = PanelApp.BL.Domain.Meeting.File;

namespace PanelApp.BL.MeetingManager;

public class MeetingManager : IMeetingManager
{
    private readonly IMeetingRepository _meetingRepository;
    private readonly IPanelRepository _panelRepository;
    private readonly string _apiKey;
    private readonly ILogger<MeetingManager> _logger;

    public MeetingManager(IMeetingRepository meetingRepository, IPanelRepository panelRepository,
        IConfiguration configuration, ILogger<MeetingManager> logger)
    {
        _meetingRepository = meetingRepository;
        _panelRepository = panelRepository;
        //_apiKey = configuration["OpenAi:ApiKey"];
        _logger = logger;
        
         var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

    if (env != "Development")
    {
        _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        if (!string.IsNullOrWhiteSpace(_apiKey))
        {
            _logger.LogInformation("✔️ OpenAI API key succesvol opgehaald uit environment (Production)");
        }
        else
        {
            _logger.LogError("❌ OpenAI API key niet gevonden in environment (Production)");
            throw new InvalidOperationException("Geen geldige OpenAI API key gevonden in environment.");
        }
    }
    else
    {
        _apiKey = configuration["OpenAi:ApiKey"];

        if (!string.IsNullOrWhiteSpace(_apiKey))
        {
            _logger.LogInformation("✔️ OpenAI API key succesvol opgehaald uit appsettings (Development)");
        }
        else
        {
            _logger.LogError("❌ OpenAI API key niet gevonden in appsettings (Development)");
            throw new InvalidOperationException("Geen geldige OpenAI API key gevonden in appsettings.");
        }
    }
}
    

    public PanelPage AddPanelPage(long panelId, Status status)
    {
        var panel = _panelRepository.ReadPanel(panelId);
        PanelPage panelPage = new PanelPage
        {
            Panel = panel,
            Status = status
        };
        
        _meetingRepository.CreatePanelPage(panelPage);
        
        return panelPage;
    }
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<VoteOption> voteOption, PanelPage panelPage, VoteOptionType selectedVoteOptionType, Period period, bool isPublic)
    {
        period.StartDate = DateTime.SpecifyKind(period.StartDate, DateTimeKind.Utc);
        period.EndDate = DateTime.SpecifyKind(period.EndDate, DateTimeKind.Utc);
        
        Recommendation recommendation = new Recommendation
        {
            Title = title,
            Description = description,
            Status = status,
            VoteOptions = voteOption,
            PanelPage = panelPage,
            SelectedVoteOptionType = selectedVoteOptionType,
            Period = period,
            IsPublic = isPublic
        };
 
        var errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(recommendation, new ValidationContext(recommendation), errors,
            validateAllProperties: true);

        if (!isValid)
        {
            IEnumerable<string> errorMessages = errors.Select(error => error.ErrorMessage); 
            string errorMessageCombined = string.Join("|", errorMessages);

            throw new ValidationException(errorMessageCombined);
        }
        
        _meetingRepository.CreateRecommendation(recommendation);
        
        return recommendation;
    }
    
    public void RemoveRecommendation(long id)
    {
        var recommendation = _meetingRepository.ReadRecommendationWithVoteOptions(id);
        _meetingRepository.DeleteRecommendation(recommendation);
    }

    public Recommendation UpdateRecommendation(long id, string title, string description, Status status, PanelPage panelPage, Period period, bool isPublic, bool isExecuted, string explanation)
    {
        var recommendation = _meetingRepository.ReadRecommendation(id);

        recommendation.Title = title;
        recommendation.Description = description;
        recommendation.Status = Status.OPEN; 
        recommendation.PanelPage = panelPage;
        recommendation.Period = period;
        recommendation.IsPublic = isPublic;
        recommendation.IsExecuted = isExecuted;
        recommendation.Explanation = explanation;

        var errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(recommendation, new ValidationContext(recommendation), errors, true);
        if (!isValid)
        {
            throw new ValidationException(string.Join("|", errors.Select(e => e.ErrorMessage)));
        }

        _meetingRepository.UpdateRecommendation(recommendation);
        return recommendation;
    }
    
    public VoteOption AddVoteOption(long recommendationId)
    {
        var recommendation = _meetingRepository.ReadRecommendationWithVoteOptions(recommendationId);

        VoteOption voteOption;
        
        if (recommendation.SelectedVoteOptionType == VoteOptionType.MAJORITY)
        {
            voteOption = new VoteOption
            {
                VoteOptionType = VoteOptionType.MAJORITY,
                Recommendation = recommendation
            };
        }
        else if (recommendation.SelectedVoteOptionType == VoteOptionType.OPINION)
        {
            voteOption = new VoteOption
            {
                VoteOptionType = VoteOptionType.OPINION,
                Recommendation = recommendation
            };
        }
        else
        {
            throw new Exception("Unknown vote option type");
        }

        _meetingRepository.CreateVoteOption(voteOption);
        return voteOption;
    }

    public VoteOption GetVoteOptionWithVotes(long id)
    {
        return _meetingRepository.ReadVoteOptionWithVotes(id); 
    }
    
    public Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, VoteDetailType voteDetailType)
    {
        var existingVote = voteOption.Votes.FirstOrDefault(v => v.PanelMember.Id == panelMember.Id);
    
        if (existingVote != null)
        {
            throw new InvalidOperationException("Je hebt al gestemd op deze aanbeveling.");
        }
        
        var vote = new Vote
        {
            PanelMember = panelMember,
            VoteOption = voteOption,
            Amount = amount,
            VoteDetailType = voteDetailType
        };

        switch (voteOption.VoteOptionType)
        {
            case VoteOptionType.MAJORITY:
                if (voteDetailType == VoteDetailType.SUPPORTER)
                    voteOption.SupporterCount += amount;
                else if (voteDetailType == VoteDetailType.OPPOSITION)
                    voteOption.OppositionCount += amount;
                break;

            case VoteOptionType.OPINION:
                if (voteDetailType == VoteDetailType.AGREE)
                    voteOption.AgreeCount += amount;
                else if (voteDetailType == VoteDetailType.NEUTRAL)
                    voteOption.NeutralCount += amount;
                else if (voteDetailType == VoteDetailType.DISAGREE)
                    voteOption.DisagreeCount += amount;
                break;
        }
        
        var errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(vote, new ValidationContext(vote), errors, true);
        if (!isValid)
        {
            throw new ValidationException(string.Join("|", errors.Select(e => e.ErrorMessage)));
        }

        _meetingRepository.CreateVote(vote);
        return vote;
    }
    
    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPosts(id);
    }
    
    public PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(id);
    }

    public PanelPage GetPanelPage(long panelPageId)
    {
        return _meetingRepository.ReadPanelPage(panelPageId);
    }

    public Recommendation GetRecommendationByPanelAndPanelPage(long id)
    {
        return _meetingRepository.ReadRecommendationByPanelAndPanelPage(id);
    }
    
    public void RemoveVoteOption(long id)
    {
        var voteOption = _meetingRepository.ReadVoteOptionWithVotes(id);
        if (voteOption != null)
        {
            _meetingRepository.DeleteVoteOption(voteOption);
        }
    }

    public void UpdateMeetingSummary(long meetingId, string summary)
    {
        var meeting = _meetingRepository.ReadMeeting(meetingId);
        meeting.Summary = summary;
        _meetingRepository.UpdateMeeting(meeting);
    }
    
    public void UpdateMeeting(Meeting meeting)
    {
        _meetingRepository.UpdateMeeting(meeting);
    }
    
    public async Task<String> SummarizeTextFilesWithAi(string textToSummarize)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization",$"Bearer {_apiKey}");

        var body = new
        {
            model = "gpt-4.1-nano",
            messages = new[]
            {
                new { role = "system", content = "U bent een nuttige assistent." },
                new { role = "user", content = $"Som de inhoud van de volgende rapporten kort samen in één overzichtelijke samenvatting.: \n\n{textToSummarize}" }
            }
        };
        var json = JsonSerializer.Serialize(body);
        var contentPayload = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await (client.PostAsync("https://api.openai.com/v1/chat/completions", contentPayload));
        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"OpenAI API Error: {response.StatusCode} - {result}");
        }
        using var doc = JsonDocument.Parse(result);
        var message = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content");
        return message.ToString();
    }

    public Panel GetPanelFromMeeting(long meetingId)
    {
        var meeting = _meetingRepository.ReadMeetingWithPanel(meetingId);
        return _panelRepository.ReadPanel(meeting.Id);
    }

    public Meeting GetMeeting(long meetingId)
    {
        return _meetingRepository.ReadMeeting(meetingId);
    }

    public Timeline AddTimeline(long panelPageId, string title, List<Step> steps)
    {
        var panelPage = _meetingRepository.ReadPanelPage(panelPageId);
        var timeline = new Timeline
        {
            Title = title,
            PanelPage = panelPage,
            Steps = new List<Step>()
        };
        
        var errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(timeline, new ValidationContext(timeline), errors,
            validateAllProperties: true);

        if (!isValid)
        {
            IEnumerable<string> errorMessages = errors.Select(error => error.ErrorMessage); 
            string errorMessageCombined = string.Join("|", errorMessages);

            throw new ValidationException(errorMessageCombined);
        }
        
        _meetingRepository.CreateTimeline(timeline);
        return timeline;
    }
    
    public Step AddStep(string title, string description, PeriodTimeline period, Timeline timeline) 
    {
        if (period.StartDate.HasValue)
            period.StartDate = DateTime.SpecifyKind(period.StartDate.Value, DateTimeKind.Utc);

        if (period.EndDate.HasValue)
            period.EndDate = DateTime.SpecifyKind(period.EndDate.Value, DateTimeKind.Utc);

        var step = new Step
        {
            Title = title,
            Description = description,
            Period = period,
            Timeline = timeline
        };

        _meetingRepository.CreateSteps(step);
        return step;
    }
    
    public Timeline GetTimelineWithSteps(long id)
    {
        return _meetingRepository.ReadTimelineWithSteps(id);
    }
    
    public Step AddRecommendationToStep(long stepId, long recommendationId)
    {
        var step = _meetingRepository.ReadStepWithRecommendations(stepId);
        var recommendation = _meetingRepository.ReadRecommendation(recommendationId);

        if (recommendation != null)
        {
            step.Recommendations.Add(recommendation); 
            _meetingRepository.UpdateStep(step);   
        }

        return step;
    }


    public Step GetStepWithRecommendations(long stepId)
    {
        return _meetingRepository.ReadStepWithRecommendations(stepId);
    }
    
    public List<Recommendation> GetTimelineWithRecommendations(long panelPageId)
    {
        var panelPage = _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panelPageId);
        return panelPage.Recommendations?.ToList() ?? new List<Recommendation>();
    }
    
    public void UpdateTimeline(long timelineId, string title, List<Step> updatedSteps)
    {
        var timeline = _meetingRepository.ReadTimelineWithSteps(timelineId);
        if (timeline == null) return;

        timeline.Title = title;

        foreach (var updatedStep in updatedSteps)
        {
            var existingStep = _meetingRepository.ReadStepWithRecommendations(updatedStep.Id);
            if (existingStep != null)
            {
                existingStep.Title = updatedStep.Title;
                existingStep.Description = updatedStep.Description;
                existingStep.Period = updatedStep.Period;

                if (updatedStep.Recommendations != null)
                {
                    var recs = updatedStep.Recommendations
                        .Select(r => _meetingRepository.ReadRecommendationWithVoteOptions(r.Id))
                        .Where(r => r != null)
                        .ToList();

                    existingStep.Recommendations = recs;
                }
                else
                {
                    existingStep.Recommendations = new List<Recommendation>();
                }

                _meetingRepository.UpdateStep(existingStep);
            }
        }

        _meetingRepository.UpdateTimeline(timeline);
    }
    
    public void UpdateStep(Step step)
    {
        _meetingRepository.UpdateStep(step);
    }
    
    public File AddFileToStep(long stepId, File file) {
        var step = _meetingRepository.ReadStepWithFile(stepId);

        file.Step = step;
        _meetingRepository.CreateFileToStep(stepId, file);
        
        return file;
    }

    public void RemoveStep(long stepId)
    {
        var step = _meetingRepository.ReadStepWithRecommendations(stepId);
        _meetingRepository.DeleteStep(step);
    }

    public Meeting GetMeetingWithFiles(long meetingId)
    {
        return _meetingRepository.ReadMeetingWithFiles(meetingId);
    }


    public Recommendation GetRecommendation(long recommendationId)
    {
        return _meetingRepository.ReadRecommendation(recommendationId);
    }
    
    public void UpdatePanelPage(PanelPage panelPage)
    {
        _meetingRepository.UpdatePanelPage(panelPage);
    }
    
    public PanelPage GetPanelPageWithContents(long panelPageId)
    {
        return _meetingRepository.ReadPanelPageWithContents(panelPageId);
    }
    
    public Content AddContentToPanelPage(long panelPageId, InformationType informationType, string value, VisibilityType visibility)
    {
        var panelPage = _meetingRepository.ReadPanelPageWithContents(panelPageId);
    
        if (panelPage == null)
            throw new Exception("Panel page not found");

        Content content = new Content
        {
            PanelPage = panelPage,
            Type = informationType,
            Value = value,
            Visibility = visibility
        };
        
        _meetingRepository.CreateContent(content);
    
        return content;
    }

    public void UpdateContent(Content content)
    {
        _meetingRepository.UpdateContent(content);
    }
    
    public PanelPage GetPanelPageWithMeeting(long panelPageId)
    {
        return _meetingRepository.ReadPanelPageWithMeeting(panelPageId);
    }

    public Meeting AddMeeting(long panelpageId, string title, string description)
    {
        var meet = _meetingRepository.ReadPanelPageWithMeeting(panelpageId);
        var meeting = new Meeting
        {
            Title = title,
            Description = description,
            PanelPage = meet
        };

        _meetingRepository.CreateMeeting(meeting);
        return meeting;
    }
}