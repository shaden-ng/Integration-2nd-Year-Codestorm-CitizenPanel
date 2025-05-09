using System.Collections;
using System.Text;
using System.Text.Json;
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
    
    public MeetingManager(IMeetingRepository meetingRepository, IUserRepository userRepository,IPanelRepository panelRepository)
    {
        _meetingRepository = meetingRepository;
        _userRepository = userRepository;
        _panelRepository = panelRepository;
    }
    
    public PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation)
    {
        var panel = _panelRepository.ReadPanel(panelId);
        PanelPage panelPage = new PanelPage
        {
            // Title = panel.Name,
            // Description = panel.Description,
            Panel = panel,
            Status = status,
            Recommendations = recommendation
        };
        //TODO validation
        _meetingRepository.CreatePanelPage(panelPage);
        
        return panelPage;
    }
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<VoteOption> voteOption, PanelPage panelPage, string selectedVoteOptionType)
    {
        Recommendation recommendation = new Recommendation
        {
            Title = title,
            Description = description,
            Status = status,
            VoteOptions = voteOption,
            PanelPage = panelPage,
            SelectedVoteOptionType = selectedVoteOptionType
        };
        //TODO validation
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

    public VoteOption GetVoteOptionWithVotesById(long id)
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
        //TODO validation
        _meetingRepository.CreateVote(vote);
        return vote;
    }

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPanel(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPanel(id);
    }

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(id);
    }

    public PanelPage GetPanelPage(long panelPageId)
    {
        return _meetingRepository.ReadPanelPage(panelPageId);
    }
    
    public async Task SummarizeTextFilesWithAi(List<string> filePaths)
    {
        var apiKey =
            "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";
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization",$"Bearer {apiKey}");
        var combinedContent = new StringBuilder();
        int i = 1;
        foreach (var file in filePaths)
        {
            string content = await File.ReadAllTextAsync(file);
            combinedContent.AppendLine($"--- Content from File {i} ---\n");
            combinedContent.AppendLine($"{content}\n\n");
            i++;
        }

        var body = new
        {
            model = "gpt-o4-mini",
            messages = new[]
            {
                new { role = "system", content = "You are a helpful assistant." },
                new { role = "user", content = $"Summarize the following documents, briefly: \n\n{combinedContent}" }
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
        Console.WriteLine(message);
        //Change this code to return message.
        
    }
}
