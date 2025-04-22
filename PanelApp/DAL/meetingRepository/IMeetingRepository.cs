using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.meetingRepository;

public interface IMeetingRepository
{
    PanelPage CreatePanelPage(PanelPage panelPage);
    Recommendation CreateRecommendation(Recommendation recommendation);
    PanelPage ReadPanelPageWithRecommendationAndVotesById(long id);
    void CreateVoteOption(VoteOption voteOption);
    Recommendation ReadRecommendationWithVoteOptionsById(long id);
    VoteOption ReadVoteOptionWithVotesById(long id);
    void CreateVote(Vote vote);
}