using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.DAL.MeetingRepository;

public interface IMeetingRepository
{
    public PanelPage CreatePanelPage(PanelPage panelPage);
    public Recommendation CreateRecommendation(Recommendation recommendation);
    public PanelPage ReadPanelPage(long panelPageId);
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPosts(long id);

    void CreateVoteOption(VoteOption voteOption);
    void CreateVote(Vote vote);
    //PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id);
    void UpdateMeeting(Meeting meeting);
    Meeting ReadMeeting(long id);
    public Recommendation ReadRecommendationWithVoteOptions(long id);
    public VoteOption ReadVoteOptionWithVotes(long id);
    public Meeting ReadMeetingWithPanel(long id);
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFiles(long id);
}