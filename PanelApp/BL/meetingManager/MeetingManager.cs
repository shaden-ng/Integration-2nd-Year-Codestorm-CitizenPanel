using System.Collections;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.meetingRepository;
using PanelApp.DAL.userRepository;

namespace PanelApp.BL.meetingManager;

public class MeetingManager : IMeetingManager
{
    
    private readonly IMeetingRepository _meetingRepository;
    private readonly IUserRepository _userRepository;

    public MeetingManager(IMeetingRepository meetingRepository, IUserRepository userRepository)
    {
        _meetingRepository = meetingRepository;
        _userRepository = userRepository;
    }
    
    public PanelPage AddPanelPage(string title, string description, Status status, ICollection<Recommendation> recommendation)
    {
        PanelPage panelPage = new PanelPage
        {
            Title = title,
            Description = description,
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

    public PanelPage GetPanelPageWithRecommendationById(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationAndVotesById(id);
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
}