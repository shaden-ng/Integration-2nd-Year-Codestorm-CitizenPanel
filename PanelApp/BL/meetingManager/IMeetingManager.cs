using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.meetingManager;

public interface IMeetingManager
{
    PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation);
    Recommendation AddRecommendation(string title, string description, Status status,
        ICollection<VoteOption> voteOption, PanelPage panelPage, string selectedVoteOptionType, Period period);
    //PanelPage GetPanelPageWithRecommendationAndVotesAndPanel(long id); //Shouldn't this be in the panel manager????
    PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id); //I'm leaving it here but ????

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id);
    PanelPage GetPanelPage(long panelPageId);
    VoteOption AddVoteOption(long recommendationId);
    VoteOption GetVoteOptionWithVotes(long id);
    Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, string voteType);
    void UpdateMeetingSummary(long meetingId, string summary);
    public Task<String> SummarizeTextFilesWithAi(string textToSummarize);
}