using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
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
    
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanel(long id)
    {
        return _context.PanelPages
            .Include(p => p.Recommendations)
            .ThenInclude(r => r.VoteOptions).Include(pp => pp.Panel)
            .SingleOrDefault(p => p.Id == id);
    }
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id)
    {
        return _context.PanelPages
            .Include(pp => pp.Recommendations)
            .ThenInclude(r => r.VoteOptions).Include(pp => pp.Panel)
            .Include(pp=> pp.Panel.Meetings)
            .SingleOrDefault(pp => pp.Id == id);
    }

    public PanelPage ReadPanelPage(long panelPageId)
    {
        return _context.PanelPages.Find(panelPageId);
    }

    public void CreateVoteOption(VoteOption voteOption)
    {
        _context.VoteOptions.Add(voteOption);
        _context.SaveChanges();
    }
    
    public Recommendation ReadRecommendationWithVoteOptionsById(long id)
    {
        return _context.Recommendations
            .Include(r => r.VoteOptions)
            .FirstOrDefault(r => r.Id == id);
    }

    public VoteOption ReadVoteOptionWithVotesById(long id)
    {
        return _context.VoteOptions
            .Include(v => v.Votes)
            .FirstOrDefault(v => v.Id == id);
    }

    public void CreateVote(Vote vote)
    {
        _context.Votes.Add(vote);
        _context.SaveChanges();
    }

    public void UpdateMeeting(Meeting meeting)
    {
        _context.Meetings.Update(meeting);
        _context.SaveChanges();
    }

    public Meeting ReadMeeting(long id)
    {
        return _context.Meetings.FirstOrDefault(m => m.Id == id);
    }




}