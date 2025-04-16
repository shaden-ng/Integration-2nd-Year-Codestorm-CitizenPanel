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
}
