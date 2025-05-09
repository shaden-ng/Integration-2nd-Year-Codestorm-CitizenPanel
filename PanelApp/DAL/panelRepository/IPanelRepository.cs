using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.panelRepository;

public interface IPanelRepository
{
    /*
     * Managing panels
     */
    public Panel UpdatePanel(Panel panel);
    void DeletePanel(long panelId);
    public void CreatePanel(Panel panel);
    public Panel ReadPanelWithPanelManager(long panelId);
    public IEnumerable<Panel> ReadAllPanelsWithPanelPage();
    public Panel ReadPanelByIdWithPanelPage(long panelId);
    public Panel ReadPanel(long panelId);
    public IEnumerable<Panel> ReadPanelsWithPanelPageByOrganization(string organizationEmail);

    /*
     * Users
     */
    public IdentityUser ReadUserById(string userId);
    
    /*
     * Organizations
     */
    public Organization ReadOrgByUserName(string userId);
    public void CreateOrg(Organization organization);
    
    /*
     * AdminPlatforms
     */
    public AdminPlatform ReadAdminPlatform(long adminPlatformId);
    public Panel ReadPanelWithPanelCriteria(int id);
    public IEnumerable<Meeting> ReadPanelMeetings(int id);
}
    