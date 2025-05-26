using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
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

    public Panel GetPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(long id);
    public IEnumerable<Meeting> GetPanelMeetings(int id);

    public IEnumerable<CitizenCharacteristic> GetKnownCharacteristicsByPanel(long panelId);
    public IEnumerable<CitizenCharacteristic> GetUnknownCharacteristicsByPanel(long panelId);

}