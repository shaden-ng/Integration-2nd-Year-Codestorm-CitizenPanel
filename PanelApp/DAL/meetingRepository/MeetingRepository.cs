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

    public Recommendation ReadRecommendationById(long id)
    {
        return _context.Recommendations.Find(id);
    }

    public Recommendation ReadRecommendationWithVotes(long id)
    {
        return _context.Recommendations
            .Include(r => r.Votes)
            .FirstOrDefault(p => p.Id == id);
    }
    
    public Vote ReadVoteById(long id)
    {
        return _context.Votes.Find(id);
    }
    
    // public void UpdateVotes(long votes, long totalAmount)
    // {
    //     var vote = ReadVoteById(votes);
    //     
    //     vote.VoteId = totalAmount;
    //     _context.SaveChanges();
    // }
    
    public void CreateVote(Vote vote)
    {
        _context.Votes.Add(vote);
        _context.SaveChanges();
    }
    
    //create votes en daarna update votes
}