using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.MeetingManager;

public interface IMeetingManager
{
    Recommendation AddRecommendation(string title, string description, Status status,
        ICollection<VoteOption> voteOption, PanelPage panelPage, VoteOptionType selectedVoteOptionType, Period period);
    //PanelPage GetPanelPageWithRecommendationAndVotesAndPanel(long id); //Shouldn't this be in the panel manager????
    //PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(long id); //I'm leaving it here but ????
    PanelPage GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFiles(long id); //I'm leaving it here but ????


    public PanelPage GetPanelPageWithRecommendationAndVotesAndPosts(long id);
    PanelPage GetPanelPage(long panelPageId);
    VoteOption AddVoteOption(long recommendationId);
    VoteOption GetVoteOptionWithVotes(long id);
    Vote AddVote(PanelMember panelMember, VoteOption voteOption, long amount, VoteDetailType voteType);
    //void UpdateMeetingSummary(long meetingId, string summary);
    void UpdateMeeting(Meeting meeting);
    public Task<String> SummarizeTextFilesWithAi(string textToSummarize);
    public PanelPage AddPanelPage(long panelId, Status status, ICollection<Recommendation> recommendation);
    public Panel GetPanelFromMeeting(long meetingId);
    public Meeting GetMeeting(long meetingId);
}