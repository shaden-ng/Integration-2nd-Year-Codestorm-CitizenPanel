using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.DAL.EF;
using File = PanelApp.BL.Domain.Meeting.File;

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
    
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(long id)
    {
        return _context.PanelPages
            .Include(m => m.Meetings)
            .Include(p => p.Panel)
            .ThenInclude(pm => pm.Members)
            .Include(pp => pp.ProgressPosts)
            .Include(c => c.Contents)
            .Include(pp => pp.Recommendations)
            .ThenInclude(r => r.VoteOptions)
            .Include(pp => pp.Posts)
            .Include(t => t.Timeline)
            .ThenInclude(s => s.Steps)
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
            .SingleOrDefault(r => r.Id == id);
    }

    public VoteOption ReadVoteOptionWithVotes(long id)
    {
        return _context.VoteOptions
            .Include(v => v.Votes)
            .SingleOrDefault(v => v.Id == id);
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
            .SingleOrDefault(r => r.Id == id);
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
        return _context.Meetings.SingleOrDefault(m => m.Id == id);
    }
    
    public Meeting ReadMeetingWithPanel(long id)
    {
        return _context.Meetings
            // .Include(m => m.Panel)
            .SingleOrDefault(m => m.Id == id);
    }

    public void CreateTimeline(Timeline timeline)
    {
        _context.Timelines.Add(timeline);
        _context.SaveChanges();
    }
    
    public void CreateSteps(Step step)
    {
        _context.Steps.Add(step);
        _context.SaveChanges();
    }
    
    public Timeline ReadTimelineWithSteps(long id)
    {
        return _context.Timelines
            .Include(t => t.Steps)
            .Include(t => t.PanelPage)
            .ThenInclude(pp => pp.Panel)
            .SingleOrDefault(t => t.Id == id);
    }

    public Recommendation ReadRecommendation(long recommendationId)
    {
        return _context.Recommendations.Find(recommendationId);
    }

    public Step ReadStepWithRecommendations(long stepId)
    {
        return _context.Steps
            .Include(f => f.Files)
            .Include(s => s.Timeline)
            .ThenInclude(t => t.PanelPage)
            .Include(s => s.Recommendations)
            .ThenInclude(r => r.VoteOptions)
            .ThenInclude(v => v.Votes)
            .SingleOrDefault(s => s.Id == stepId);
    }
    
    public Timeline UpdateTimeline(Timeline timeline)
    {
        _context.Timelines.Update(timeline);
        _context.SaveChanges();
        return timeline;
    }
    
    public void UpdateStep(Step step)
    {
        _context.Steps.Update(step);
        _context.SaveChanges();
    }
    
    public void CreateFileToStep(long stepId, File file)
    {
        _context.Files.Add(file);
        _context.SaveChanges();
    }
    
    public Step ReadStepWithFile(long stepId)
    {
        return _context.Steps
            .Include(s => s.Files)
            .SingleOrDefault(s => s.Id == stepId);
    }
    
    public void DeleteStep(Step step)
    {
        _context.Steps.Remove(step);
        _context.SaveChanges();
    }
    
    public void UpdatePanelPage(PanelPage panelPage)
    {
        _context.PanelPages.Update(panelPage);
        _context.SaveChanges();
    }
    
    public PanelPage ReadPanelPageWithContents(long panelPageId)
    {
        return _context.PanelPages
            .Include(p => p.Contents)
            .SingleOrDefault(p => p.Id == panelPageId);
    }

    public void CreateContent(Content content)
    {
        _context.Contents.Add(content);
        _context.SaveChanges();
    }
    
    public void UpdateContent(Content content)
    {
        _context.Contents.Update(content);
        _context.SaveChanges();
    }

    public Meeting ReadMeetingWithFiles(long meetingId)
    {
        return _context.Meetings
            .Include(m => m.Files)
            .SingleOrDefault(m => m.Id == meetingId);
    }
    
    public Meeting CreateMeeting(Meeting meeting)
    {
        _context.Meetings.Add(meeting);
        _context.SaveChanges();
        return meeting;
    }
    
    public PanelPage ReadPanelPageWithMeeting(long panelId)
    {
        return _context.PanelPages
            .Include(p => p.Meetings)
            .ThenInclude(m => m.Files)
            .SingleOrDefault(m => m.Id == panelId);
    }
}