using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.panelManager;

public interface IPanelManager
{
    /*
     * Panels
     */
    
    public Panel AddPanel(string name, int size, string logo, string userName);
    public void RemovePanel(long panelId);
    public Panel ChangePanel(long panelId, string name, int size, string logo);

    public IEnumerable<Panel> GetMyPanels();

    public Panel GetPanel(long panelId);
    
}