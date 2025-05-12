using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.DAL.meetingRepository;

public interface IMeetingRepository
{
    PanelPage CreatePanelPage(PanelPage panelPage);
    Recommendation CreateRecommendation(Recommendation recommendation);
    PanelPage ReadPanelPage(long panelPageId);
    public PanelPage ReadPanelPageWithRecommendationAndVotesAndPosts(long id);
    void CreateVoteOption(VoteOption voteOption);
    Recommendation ReadRecommendationWithVoteOptionsById(long id);
    VoteOption ReadVoteOptionWithVotesById(long id);
    void CreateVote(Vote vote);
    PanelPage ReadPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id);
    void UpdateMeeting(Meeting meeting);
    Meeting ReadMeeting(long id);

}