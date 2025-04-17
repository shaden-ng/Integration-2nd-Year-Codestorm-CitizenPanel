using System.Collections;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.panelManager;
using PanelApp.DAL.meetingRepository;
using PanelApp.DAL.panelRepository;

namespace PanelApp.BL.meetingManager;

public class MeetingManager : IMeetingManager
{
    
    private readonly IMeetingRepository _meetingRepository;
    private readonly IPanelRepository _panelRepository;
    
    public MeetingManager(IMeetingRepository meetingRepository, IPanelRepository panelRepository)
    {
        _meetingRepository = meetingRepository;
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
        //TODO validation
        _meetingRepository.CreatePanelPage(panelPage);
        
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
        _meetingRepository.CreateRecommendation(recommendation);
        
        return recommendation;
    }

    public PanelPage GetPanelPageWithRecommendationById(long id)
    {
        return _meetingRepository.ReadPanelPageWithRecommendationById(id);
    }

    public PanelPage GetPanelPagelById(long panelPageId)
    {
        return _meetingRepository.ReadPanelPageById(panelPageId);
    }
}
