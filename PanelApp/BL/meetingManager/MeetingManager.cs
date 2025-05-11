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
            Panel = panel,
            Status = status,
            Recommendations = recommendation
        };
        
        _meetingRepository.CreatePanelPage(panelPage);
        
        return panelPage;
    }
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<VoteOption> voteOption, PanelPage panelPage, VoteOptionType selectedVoteOptionType, Period period)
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

    public PanelPage GetPanelPage(long panelPageId)
    {
        return _meetingRepository.ReadPanelPage(panelPageId);
    }
}
