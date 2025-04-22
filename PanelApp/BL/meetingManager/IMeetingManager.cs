using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.meetingManager;

public interface IMeetingManager
{
    PanelPage AddPanelPage(string title, string description, Status status, long panelId, ICollection<Recommendation> recommendation);

    Recommendation AddRecommendation(string title, string description, Status status, ICollection<Vote> votes,
        PanelPage panelPage);
    PanelPage GetPanelPageWithRecommendationById(long id);
    PanelPage GetPanelPagelById(long panelPageId);
    Recommendation GetRecommendationById(long id);
    Recommendation GetRecommendationWithVotes(long id);
    Vote GetVoteById(long id);
    // void UpdateVotes(long votes, long totalAmount);
}