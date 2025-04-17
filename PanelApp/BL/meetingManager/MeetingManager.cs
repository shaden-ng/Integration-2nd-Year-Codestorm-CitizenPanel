using System.Collections;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.meetingRepository;

namespace PanelApp.BL.meetingManager;

public class MeetingManager : IMeetingManager
{
    
    private readonly IMeetingRepository _repository;

    public MeetingManager(IMeetingRepository repository)
    {
        _repository = repository;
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
        _repository.CreatePanelPage(panelPage);
        
        return panelPage;
    }
    
    public Recommendation AddRecommendation(string title, string description, Status status, ICollection<Vote> votes, PanelPage panelPage)
    {
        Recommendation recommendation = new Recommendation
        {
            Title = title,
            Description = description,
            Status = status,
            Votes = votes,
            PanelPage = panelPage
        };
        //TODO validation
        _repository.CreateRecommendation(recommendation);
        
        return recommendation;
    }

    public PanelPage GetPanelPageWithRecommendationById(long id)
    {
        return _repository.ReadPanelPageWithRecommendationById(id);
    }

    public Recommendation GetRecommendationById(long id)
    {
        return _repository.ReadRecommendationById(id);
    }

    public Recommendation GetRecommendationWithVotes(long id)
    {
        return _repository.ReadRecommendationWithVotes(id);
    }

    public Vote GetVoteById(long id)
    {
        return _repository.ReadVoteById(id);
    }

    // public void UpdateVotes(long votes, long totalAmount)
    // {
    //     var vote = _repository.ReadVoteById(votes);
    //     vote.AgreementTotalVote = totalAmount;
    //     vote.DisagreementTotalVote = totalAmount;
    //     
    //     _repository.UpdateVotes(votes, totalAmount);
    // }
    
    //create votes en daarna update votes
}
