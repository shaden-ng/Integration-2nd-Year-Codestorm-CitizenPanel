using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.PanelManager;

public interface IPanelManager
{
    /*
     * Panels
     */
    public Panel AddPanel(string name,string description, int size, string logo, Organization organization, PanelCriteria panelCriteria);
    public void RemovePanel(long panelId);
    public Panel UpdatePanel(long id, string name, string description, int size, string logo);
    public Panel UpdatePanel(Panel panel);

    public IEnumerable<Panel> GetAllPanelsWithPanelPage();

    public Panel GetPanelWithPanelPage(long panelId);
    public Panel GetPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(long id);
    public Panel GetPanel(long panelId);
    IEnumerable<Panel> GetPanelsWithPanelPageByOrganization(string organizationEmail);
    
    /*
     * Organizations
     */
    public Organization GetOrgByUsername(string userId);

    public Organization AddOrg(string userName);
    Task AddOrganizationAsync(string username, string name, string population, string numberOfProvinces, string identityUserId, string email, long adminPlatformId);
    
    /*
     * Admin Platform
     */
    public AdminPlatform GetAdminPlatform(long adminPlatformId);

    public Panel GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(long id);
    //public Panel GetPanelWithPanelCriteria(long id);
    public Panel GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristicsAndPanelManager(long id);


    public IEnumerable<Meeting> GetPanelMeetings(long id);
    public Panel GetPanelWithReserveesAndCriteria(long id);
    public IEnumerable<Candidate> GetPanelReservees(long id);
    public Panel GetPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(long id);

    public IEnumerable<CitizenCharacteristic> GetKnownCharacteristicsByPanel(long panelId);
    public IEnumerable<CitizenCharacteristic> GetUnknownCharacteristicsByPanel(long panelId);

    public Panel GetPanelWithReserveesAndMembersWithCharacteristics(long panelId);
    void AddCandidateToReservees(Candidate candidate, Panel panel);
    public Panel GetPanelWithMeeting(long panelId);
    public Meeting AddMeeting(long meetingId, string title, string description, DateTime meetingDate, Panel panel);
}