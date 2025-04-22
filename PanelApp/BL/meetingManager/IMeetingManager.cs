using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.meetingManager;

public interface IMeetingManager
{
    PanelPage AddPanelPage(string title, string description, Status status, ICollection<Recommendation> recommendation);
    Recommendation AddRecommendation(string title, string description, Status status,
        ICollection<VoteOption> voteOption, PanelPage panelPage, string selectedVoteOptionType);
    PanelPage AddPanelPage(string title, string description, Status status, long panelId, ICollection<Recommendation> recommendation);

    Recommendation AddRecommendation(string title, string description, Status status, ICollection<Vote> votes,
        PanelPage panelPage);
    PanelPage GetPanelPageWithRecommendationById(long id);
    PanelPage GetPanelPagelById(long panelPageId);
    VoteOption AddVoteOption(long recommendationId);
    VoteOption GetVoteOptionWithVotesById(long id);
    Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, string voteType);
}