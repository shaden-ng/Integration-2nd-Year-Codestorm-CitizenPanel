using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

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
    public Panel GetPanelWithPanelCriteria(long id);

    public IEnumerable<Meeting> GetPanelMeetings(long id);
    public Panel GetPanelWithReservees(long id);
    public IEnumerable<Candidate> GetPanelReservees(long id);

}