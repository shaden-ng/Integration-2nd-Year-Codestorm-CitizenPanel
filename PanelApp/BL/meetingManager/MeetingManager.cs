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
    
    public MeetingManager(IMeetingRepository meetingRepository, IPanelRepository panelRepository)
    {
        _meetingRepository = meetingRepository;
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
}
