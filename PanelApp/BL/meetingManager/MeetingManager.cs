using System.Collections;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.BL.panelManager;
using PanelApp.DAL.meetingRepository;
using PanelApp.DAL.userRepository;
using PanelApp.DAL.panelRepository;

namespace PanelApp.BL.meetingManager;

public class MeetingManager : IMeetingManager
{
    
    private readonly IMeetingRepository _meetingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPanelRepository _panelRepository;
    private readonly string _apiKey;
    
    public MeetingManager(IMeetingRepository meetingRepository, IUserRepository userRepository,IPanelRepository panelRepository, IConfiguration configuration)
    {
        _meetingRepository = meetingRepository;
        _userRepository = userRepository;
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
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<VoteOption> voteOption, PanelPage panelPage, string selectedVoteOptionType, Period period)
    {
        Recommendation recommendation = new Recommendation
        {
            Title = title,
            Description = description,
            Status = status,
            VoteOptions = voteOption,
            PanelPage = panelPage,
            SelectedVoteOptionType = selectedVoteOptionType,
            Period = period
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
    
    public VoteOption AddVoteOption(long recommendationId)
    {
        var recommendation = _meetingRepository.ReadRecommendationWithVoteOptionsById(recommendationId);

        VoteOption voteOption;

        if (recommendation.SelectedVoteOptionType == "Majority")
        {
            voteOption = new VoteOption
            {
                VoteOptionType = VoteOptionType.MAJORITY,
                Recommendation = recommendation
            };
        }
        else if (recommendation.SelectedVoteOptionType == "Opinion")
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
        return _meetingRepository.ReadVoteOptionWithVotesById(id); 
    }
    
    public Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, string voteType)
    {
        Vote vote = new Vote
        {
            PanelMember = panelMember,
            VoteOption = voteOption,
            Amount = amount,
            VoteType = voteType
        };
        _meetingRepository.CreateVote(vote);
        return vote;
    }

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPosts(id);
    }

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(id);
    }

    public PanelPage GetPanelPage(long panelPageId)
    {
        return _meetingRepository.ReadPanelPage(panelPageId);
    }

    public void UpdateMeetingSummary(long meetingId, string summary)
    {
        var meeting = _meetingRepository.ReadMeeting(meetingId);
        meeting.Summary = summary;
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
}
