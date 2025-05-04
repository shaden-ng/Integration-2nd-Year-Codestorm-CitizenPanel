using System.Collections;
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
    
    public MeetingManager(IMeetingRepository meetingRepository, IUserRepository userRepository,IPanelRepository panelRepository)
    {
        _meetingRepository = meetingRepository;
        _userRepository = userRepository;
        _panelRepository = panelRepository;
    }
    
    public PanelPage AddPanelPage(string title, string description, Status status, long panelId, ICollection<Recommendation> recommendation)
    {
        var panel = _panelRepository.ReadPanelById(panelId);
        PanelPage panelPage = new PanelPage
        {
            Title = title,
            Description = description,
            Status = status,
            PanelId = panelId,
            Panel = panel,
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

    public PanelPage GetPanelPageWithRecommendationById(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesById(id);
    }

    public PanelPage GetPanelPagelById(long panelPageId)
    {
        return _meetingRepository.ReadPanelPageById(panelPageId);
    }
}
