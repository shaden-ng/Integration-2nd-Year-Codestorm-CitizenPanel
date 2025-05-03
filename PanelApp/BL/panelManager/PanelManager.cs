using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.panelRepository;

namespace PanelApp.BL.panelManager;

public class PanelManager: IPanelManager
{
    private readonly IPanelRepository _repository;

    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }

    public Panel AddPanel(string name, int size, string logo, Organization organization, PanelCriteria panelCriteria)
    {
        
        Panel panel = new Panel
            {
                Name = name,
                Size = size,
                Logo = logo,
                PanelManager = organization,
                PanelCriteria = panelCriteria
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
    
    public IEnumerable<Panel> GetAllPanelsWithPanelPage()
    {
        return _repository.ReadAllPanelsWithPanelPage();
    }

    public Panel GetPanelWithPanelPage(long panelId)
    {
        return _repository.ReadPanelByIdWithPanelPage(panelId);
    }

    public Panel GetPanel(long panelId)
    {
        return _repository.ReadPanel(panelId);
    }

    public Organization GetOrgByUsername(string userId)
    {
        return _repository.ReadOrgByUserName(userId);
    }

    public Organization AddOrg(string userName, AdminPlatform adminPlatform)
    {
        throw new NotImplementedException();
    }

    public Organization AddOrg(string userName)
    {
        Organization org = new Organization
        {
         Username = userName,
         Password = "",
         AdminPlatform = new AdminPlatform()
        };
        
        _repository.CreateOrg(org);
        
        return org;
    }
    
    public AdminPlatform GetAdminPlatform(long adminPlatformId)
    {
        return _repository.ReadAdminPlatform(adminPlatformId);
    }

    public Panel GetPanelWithPanelCriteria(int id)
    {
        return _repository.ReadPanelWithPanelCriteria(id);
    }
}