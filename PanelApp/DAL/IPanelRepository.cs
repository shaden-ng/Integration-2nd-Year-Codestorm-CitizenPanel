using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;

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

    /*
     * Users
     */
    IdentityUser ReadUserById(string userId);
}
    