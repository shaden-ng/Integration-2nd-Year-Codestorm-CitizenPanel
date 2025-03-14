using PanelApp.BL.Domain.citizenpanel;
using PanelApp.DAL;

namespace PanelApp.BL;

public class PanelManager: IPanelManager
{
    private readonly IPanelRepository _repository;

    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }

    public Panel AddPanel(string name, int size, string logo, string userId)
    {
        var panelManager = _repository.ReadUserById(userId);
        Panel panel = new Panel
        {
            Name = name,
            Size = size,
            Logo = logo,
            PanelManager = panelManager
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
}