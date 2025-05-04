using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.panelManager;

public interface IPanelManager
{
    /*
     * Panels
     */

    public Panel AddPanel(string name,string description, int size, string logo, Organization organization);
    public void RemovePanel(long panelId);
    public Panel ChangePanel(long panelId, string name, int size, string logo);

    public IEnumerable<Panel> GetAllPanelsWithPanelPage();

    public Panel GetPanelByIdWithPanelPage(long panelId);

    public Panel GetPanelById(long panelId);
    IEnumerable<Panel> GetPanelsWithPanelPageByOrganization(string organizationEmail);
    void UpdatePanel(Panel panel);
    

    /*
     * Organizations
     */
    public Organization GetOrgByUsername(string userId);

    public Organization AddOrg(string userName);
    
    /*
     * Admin Platform
     */
    public AdminPlatform GetAdminPlatformById(long adminPlatformId);
    public Panel GetPanelsWithRecommendations(long id);
}