using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.meetingRepository;

public class MeetingRepository : IMeetingRepository
{
    private readonly PanelAppDbContext _context;

    public MeetingRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public PanelPage CreatePanelPage(PanelPage panelPage)
    {
        _context.PanelPages.Add(panelPage);
        _context.SaveChanges();
        return panelPage;
    }
    
    public Recommendation CreateRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();
        return recommendation;
    }
    
    public PanelPage ReadPanelPageWithRecommendationById(long id)
    {
        return _context.PanelPages
            .Include(p => p.Recommendations)
            .FirstOrDefault(p => p.Id == id);
    }

    public PanelPage ReadPanelPageById(long panelPageId)
    {
        return _context.PanelPages.Find(panelPageId);
    }
}