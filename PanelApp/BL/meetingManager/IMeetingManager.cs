using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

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
    public PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id); //I'm leaving it here but ????

    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id);
    public PanelPage GetPanelPage(long panelPageId);
    public VoteOption AddVoteOption(long recommendationId);
    public VoteOption GetVoteOptionWithVotes(long id);
    public Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, VoteDetailType voteDetailType);
    public Recommendation GetRecommendationByPanelAndPanelPage(long id);
    public void DeleteVoteOption(long id);
    public void UpdateMeetingSummary(long meetingId, string summary);
    public Task<String> SummarizeTextFilesWithAi(string textToSummarize);
    public PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation);
}