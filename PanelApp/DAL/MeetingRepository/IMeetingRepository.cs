using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using File = PanelApp.BL.Domain.meeting.File;

namespace PanelApp.DAL.MeetingRepository;

public interface IMeetingRepository
{
    public void CreatePanelPage(PanelPage panelPage);
    public void CreateRecommendation(Recommendation recommendation);
    public void DeleteRecommendation(Recommendation recommendation);
    public Recommendation UpdateRecommendation(Recommendation recommendation);
    public PanelPage ReadPanelPage(long panelPageId);
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPosts(long id);

    void CreateVoteOption(VoteOption voteOption);
    void CreateVote(Vote vote);
    public void UpdateMeeting(Meeting meeting);
    Meeting ReadMeeting(long id);
    public Recommendation ReadRecommendationWithVoteOptions(long id);
    public VoteOption ReadVoteOptionWithVotes(long id);
    public Meeting ReadMeetingWithPanel(long id);
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(long id);
    public Recommendation ReadRecommendationByPanelAndPanelPage(long id);
    public void DeleteVoteOption(VoteOption voteOption);
    public void CreateTimeline(Timeline timeline);
    public void CreateSteps(Step step);
    public Timeline ReadTimelineWithSteps(long id);
    public void CreateRecommendationToStep(long stepId, long recommendationId);
    public Step ReadStepWithRecommendations(long stepId);
    public List<Recommendation> ReadUnassignedRecommendations(long panelPageId);
    public Timeline UpdateTimeline(Timeline timeline);
    void UpdateStep(Step step);
    public void CreateFileToStep(long stepId, File file);
    public Step ReadStepWithFile(long stepId);
    public void DeleteStep(Step step);
    public Meeting ReadMeetingWithFiles(long meetingId);
}