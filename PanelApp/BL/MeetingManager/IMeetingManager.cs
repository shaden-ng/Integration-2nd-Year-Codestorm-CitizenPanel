using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
using File = PanelApp.BL.Domain.Meeting.File;

namespace PanelApp.BL.MeetingManager;

public interface IMeetingManager
{
    public Recommendation AddRecommendation(string title, string description, Status status,
        double? majorityThresholdPercentage, ICollection<VoteOption> voteOption, PanelPage panelPage,
        VoteOptionType selectedVoteOptionType, Period period, bool isPublic);
    public void DeleteRecommendation(long id);
    public Recommendation UpdateRecommendation(long id, string title, string description, Status status,
        double? majorityThresholdPercentage, PanelPage panelPage, Period period, bool isPublic, bool isExecuted,
        string explanation);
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
    public PanelPage AddPanelPage(long panelId, Status status);
    public Panel GetPanelFromMeeting(long meetingId);
    public Meeting GetMeeting(long meetingId);
    public Timeline AddTimeline(long panelPageId, string title, List<Step> steps);
    public Timeline GetTimelineWithSteps(long id);
    public Step AddStep(string title, string description, PeriodTimeline period, Timeline timeline);
    public Step AddRecommendationToStep(long stepId, long recommendationId);
    public Step GetStepWithRecommendations(long stepId);
    public List<Recommendation> GetUnassignedRecommendations(long panelPageId);
    public void UpdateTimeline(long timelineId, string title, List<Step> updatedSteps);
    public void UpdateStep(Step step);
    public File AddFileToStep(long stepId, File file);
    public void DeleteStep(long stepId);
    public Meeting GetMeetingWithFiles(long meetingId);
    public Recommendation GetRecommendation(long recommendationId);
    public void UpdatePanelPage(PanelPage panelPage);
    public PanelPage GetPanelPageWithContents(long panelPageId);
    public Content AddContentToPanelPage(long panelPageId, InformationType informationType, string value,
        VisibilityType visibility);
    public void UpdateContent(Content content);
}