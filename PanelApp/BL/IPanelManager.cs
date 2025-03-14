using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL;

public interface IPanelManager
{
    /*
     * Panels
     */
 
    /*
     *
    public string Name { get; set; }
    public int Size { get; set; }
    public int Logo { get; set; }
    public long InvitationAmount { get; set; }
     */
    public Panel AddPanel(string name, int size, string logo, string userId);
    public void RemovePanel(long panelId);
    public Panel ChangePanel(long panelId, string name, int size, string logo);
}