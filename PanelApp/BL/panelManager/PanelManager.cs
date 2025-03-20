using PanelApp.BL.Domain.citizenpanel;
using PanelApp.DAL;

namespace PanelApp.BL.panelManager;

public class PanelManager: IPanelManager
{
    private readonly IPanelRepository _repository;

    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }

    public Panel AddPanel(string name, int size, string logo, string userName)
    {
        // var user = _repository.ReadUserById(userId);
        // var panelManager = user.UserName;
        var org = _repository.GetOrgByUsername(userName);
        
        Panel panel = new Panel
        {
            Name = name,
            Size = size,
            Logo = logo,
            PanelManager = org
        };
        //TODO validation
        
        _repository.CreatePanel(panel);
        return panel;
    }

    public void RemovePanel(long panelId)
    {
        _repository.DeletePanel(panelId);
    }

    public Panel ChangePanel(long panelId, string name, int size, string logo)
    {
        Panel outdatedPanel = GetPanelWithPanelManager(panelId);
        outdatedPanel.Name = name;
        outdatedPanel.Size = size;
        outdatedPanel.Logo = logo;
        
        //TODO validate
        return _repository.UpdatePanel(outdatedPanel);
    }

    private Panel GetPanelWithPanelManager(long panelId)
    {
        return _repository.ReadPanelWithPanelManager(panelId);
    }
    
    public IEnumerable<Panel> GetMyPanels()
    {
        return _repository.ReadMyPanels();
    }

    public Panel GetPanel(long panelId)
    {
        return _repository.ReadPanel(panelId);
    }

}