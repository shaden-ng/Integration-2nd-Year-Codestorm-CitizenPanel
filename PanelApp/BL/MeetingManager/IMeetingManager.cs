using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using File = PanelApp.BL.Domain.meeting.File;

namespace PanelApp.BL.MeetingManager;

public interface IMeetingManager
{
    public Recommendation AddRecommendation(string title, string description, Status status,
        ICollection<VoteOption> voteOption, PanelPage panelPage, VoteOptionType selectedVoteOptionType, Period period,
        bool isPublic);
    public void DeleteRecommendation(long id);
    public Recommendation UpdateRecommendation(long id, string title, string description, Status status,
        PanelPage panelPage, Period period, bool isPublic);
    //PanelPage GetPanelPageWithRecommendationAndVotesAndPanel(long id); //Shouldn't this be in the panel manager????
    //PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id); //I'm leaving it here but ????
    PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(long id); //I'm leaving it here but ????


    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id);
    PanelPage GetPanelPage(long panelPageId);
    VoteOption AddVoteOption(long recommendationId);
    VoteOption GetVoteOptionWithVotes(long id);
    Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, VoteDetailType voteType);
    //void UpdateMeetingSummary(long meetingId, string summary);
    void UpdateMeeting(Meeting meeting);
    public Recommendation GetRecommendationByPanelAndPanelPage(long id);
    public void DeleteVoteOption(long id);
    public void UpdateMeetingSummary(long meetingId, string summary);
    public Task<String> SummarizeTextFilesWithAi(string textToSummarize);
    public PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation);
    public Panel GetPanelFromMeeting(long meetingId);
    public Meeting GetMeeting(long meetingId);
    public Timeline AddTimeline(long panelPageId, string title, List<Step> steps);
    public Timeline GetTimelineWithSteps(long id);
    public Step AddStep(string title, string description, PeriodTimeline period, Timeline timeline);
    void AddRecommendationToStep(long stepId, long recommendationId);
    Step GetStepWithRecommendations(long stepId);
    public List<Recommendation> GetUnassignedRecommendations(long panelPageId);
    public void UpdateTimeline(long timelineId, string title, List<Step> updatedSteps);
    public void UpdateStep(Step step);
    public void AddFileToStep(long stepId, File file);
    public void DeleteStep(long stepId);
    public Meeting GetMeetingWithFiles(long meetingId);
}