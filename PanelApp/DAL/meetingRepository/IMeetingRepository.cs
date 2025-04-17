using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.DAL.meetingRepository;

public interface IMeetingRepository
{
    void CreatePanelPage(PanelPage panelPage);
    void CreateRecommendation(Recommendation recommendation);
    PanelPage ReadPanelPageWithRecommendationById(long id);
    Recommendation ReadRecommendationById(long id);
    Recommendation ReadRecommendationWithVotes(long id);
    Vote ReadVoteById(long id);
    // void UpdateVotes(long votes, long totalAmount);
    void CreateVote(Vote vote);
}