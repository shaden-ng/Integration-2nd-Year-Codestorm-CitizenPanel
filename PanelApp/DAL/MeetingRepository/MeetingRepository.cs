using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.MeetingRepository;

public class MeetingRepository : IMeetingRepository
{
    private readonly PanelAppDbContext _context;

    public MeetingRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public void CreatePanelPage(PanelPage panelPage)
    {
        _context.PanelPages.Add(panelPage);
        _context.SaveChanges();
    }
    
    public void CreateRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();
    }

    public void DeleteRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Remove(recommendation);
        _context.SaveChanges();
    }
    
    public Recommendation UpdateRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Update(recommendation);
        _context.SaveChanges();
        return recommendation;
    }
    
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPosts(long id)
    {
        return _context.PanelPages
            .Include(p => p.Panel)
            .Include(p => p.Recommendations)
            .ThenInclude(r => r.VoteOptions)
            .ThenInclude(vo => vo.Votes)
            .Include(p => p.Posts)
            .SingleOrDefault(p => p.Id == id);
    }
    /*public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id)
    {
        return _context.PanelPages
            .Include(pp => pp.Recommendations)
            .ThenInclude(r => r.VoteOptions).Include(pp => pp.Panel)
            .Include(pp=> pp.Panel.Meetings)
            .SingleOrDefault(pp => pp.Id == id);
    }*/
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(long id)
    {
        return _context.PanelPages
            .Include(pp => pp.Recommendations)
            .ThenInclude(r => r.VoteOptions).Include(pp => pp.Panel)
            .Include(pp=> pp.Panel.Meetings)
            .ThenInclude(m=> m.Files)
            .Include(pp => pp.Posts)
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
    
    public Recommendation ReadRecommendationWithVoteOptions(long id)
    {
        return _context.Recommendations
            .Include(r => r.VoteOptions)
            .FirstOrDefault(r => r.Id == id);
    }

    public VoteOption ReadVoteOptionWithVotes(long id)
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

    public Recommendation ReadRecommendationByPanelAndPanelPage(long id)
    {
        return _context.Recommendations
            .Include(r => r.VoteOptions)
            .ThenInclude(vo => vo.Votes)
            .Include(r => r.PanelPage)
            .ThenInclude(p => p.Panel)
            .FirstOrDefault(r => r.Id == id);
    }
    
    public void DeleteVoteOption(VoteOption voteOption)
    {
        _context.VoteOptions.Remove(voteOption);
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
    
    public Meeting ReadMeetingWithPanel(long id)
    {
        return _context.Meetings
            .Include(m => m.Panel)
            //.ThenInclude(p => p.PanelPage)
            .FirstOrDefault(m => m.Id == id);
    }




}