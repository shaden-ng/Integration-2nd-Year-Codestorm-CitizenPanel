using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.MeetingRepository;
using PanelApp.DAL.UserRepository;
using PanelApp.DAL.PanelRepository;

namespace PanelApp.BL.MeetingManager;

public class MeetingManager : IMeetingManager
{
    
    private readonly IMeetingRepository _meetingRepository;
    private readonly IPanelRepository _panelRepository;
    private readonly string _apiKey;
    
    public MeetingManager(IMeetingRepository meetingRepository, IUserRepository userRepository,IPanelRepository panelRepository, IConfiguration configuration)
    {
        _meetingRepository = meetingRepository;
        _panelRepository = panelRepository;
        _apiKey = configuration["OpenAI:ApiKey"];
    }   
    
    public PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation)
    {
        var panel = _panelRepository.ReadPanel(panelId);
        PanelPage panelPage = new PanelPage
        {
            Panel = panel,
            Status = status,
            Recommendations = recommendation
        };
        
        _meetingRepository.CreatePanelPage(panelPage);
        
        return panelPage;
    }
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<VoteOption> voteOption, PanelPage panelPage, VoteOptionType selectedVoteOptionType, Period period, bool isPublic)
    {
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
    
    public void DeleteRecommendation(long id)
    {
        var recommendation = _meetingRepository.ReadRecommendationWithVoteOptions(id);
        _meetingRepository.DeleteRecommendation(recommendation);
    }

    public Recommendation UpdateRecommendation(long id, string title, string description, Status status, PanelPage panelPage, Period period, bool isPublic)
    {
        var recommendation = _meetingRepository.ReadRecommendationWithVoteOptions(id);
        if (recommendation == null)
        {
            throw new ArgumentException("Recommendation not found");
        }

        recommendation.Title = title;
        recommendation.Description = description;
        recommendation.Status = status;
        recommendation.PanelPage = panelPage;
        recommendation.Period = period;
        recommendation.IsPublic = isPublic;

        var errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(recommendation, new ValidationContext(recommendation), errors, true);

        if (!isValid)
        {
            string errorMessages = string.Join("|", errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errorMessages);
        }

        return _meetingRepository.UpdateRecommendation(recommendation);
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
    
    public void DeleteVoteOption(long id)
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
            model = "gpt-4o-mini",
            messages = new[]
            {
                new { role = "system", content = "U bent een nuttige assistent." },
                new { role = "user", content = $"Som de inhoud van de volgende rapporten samen in één overzichtelijke samenvatting: \n\n{textToSummarize}" }
            }
        };
        var json = JsonSerializer.Serialize(body);
        var contentPayload = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await (client.PostAsync("https://api.openai.com/v1/chat/completions", contentPayload));
        var result = await response.Content.ReadAsStringAsync();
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
        return _panelRepository.ReadPanel(meeting.Panel.Id);
    }

    public Meeting GetMeeting(long meetingId)
    {
        return _meetingRepository.ReadMeeting(meetingId);
    }

}
