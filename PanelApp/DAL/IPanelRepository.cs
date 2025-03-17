using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL;

public interface IPanelRepository
{
    /*
     * Managing panels
     */
    Panel UpdatePanel(Panel panel);
    void DeletePanel(long panelId);
    void CreatePanel(Panel panel);
    Panel ReadPanelWithPanelManager(long panelId);
    public IEnumerable<Panel> ReadMyPanels();
    public Panel ReadPanel(long panelId);

    /*
     * Users
     */
    public IdentityUser ReadUserById(string userId);
    
    /*
     * Organizations
     */
    public Organization GetOrgByUsername(string userId);
}
    