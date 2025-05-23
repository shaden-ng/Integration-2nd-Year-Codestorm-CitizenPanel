using System.Net;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.DAL.EF;
using File = PanelApp.BL.Domain.meeting.File;

namespace PanelApp.DAL.MeetingRepository;

public class MeetingRepository : IMeetingRepository
{
    private readonly PanelAppDbContext _context;
//later namen bekijken en dubbels weghalen en code cleaner maken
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
    
    public void CreateRecommendationToStep(long stepId, long recommendationId)
    {
        var step = _context.Steps.Include(s => s.Recommendations).FirstOrDefault(s => s.Id == stepId);
        var recommendation = _context.Recommendations.Find(recommendationId);
    
        if (step != null && recommendation != null)
        {
            step.Recommendations.Add(recommendation);
            _context.SaveChanges();
        }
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
        .FirstOrDefault(s => s.Id == stepId);
}

//manager?
    public List<Recommendation> ReadUnassignedRecommendations(long panelPageId)
    {
        var panelPage = ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panelPageId);

        var assignedIds = (panelPage.Timeline?.Steps != null)
            ? panelPage.Timeline.Steps
                .SelectMany(s => s.Recommendations ?? new List<Recommendation>())
                .Select(r => r.Id)
                .ToHashSet()
            : new HashSet<long>();

        return panelPage.Recommendations?
            .Where(r => !assignedIds.Contains(r.Id))
            .ToList() ?? new List<Recommendation>();
    }
    
    public Timeline UpdateTimeline(Timeline timeline)
    {
        _context.Timelines.Update(timeline);
        _context.SaveChanges();
        return timeline;
    }
    
    public void DeleteTimeline(Timeline timeline)
    {
        _context.Timelines.Remove(timeline);
        _context.SaveChanges();
    }
    
    public void UpdateStep(Step step)
    {
        _context.Steps.Update(step);
        _context.SaveChanges();
    }
    //ander manier zoeken
    public void CreateFileToStep(long stepId, File file)
    {
        var step = ReadStepWithFile(stepId);
        step.Files.Add(file);
        _context.SaveChanges();
    }
    
    public Step ReadStepWithFile(long stepId)
    {
       return _context.Steps
            .Include(s => s.Files)
            .FirstOrDefault(s => s.Id == stepId);
    }
    
    public void DeleteStep(Step step)
    {
        _context.Steps.Remove(step);
        _context.SaveChanges();
    }

    public Meeting ReadMeetingWithFiles(long meetingId)
    {
        return _context.Meetings
            .Include(m => m.Files)
            .FirstOrDefault(m => m.Id == meetingId);
    }

}