using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.DAL.panelRepository;

namespace PanelApp.BL.panelManager;

public class PanelManager: IPanelManager
{
    private readonly IPanelRepository _repository;

    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }

    public Panel AddPanel(string name,string description, int size, string logo, Organization organization)
    {
        Panel panel = new Panel
            {
                Name = name,
                Description = description,
                Size = size,
                Logo = logo,
                PanelManager = organization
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

    public Panel GetPanelByIdWithPanelPage(long panelId)
    {
        return _repository.ReadPanelByIdWithPanelPage(panelId);
    }

    public Panel GetPanelById(long panelId)
    {
        return _repository.ReadPanelById(panelId);
    }

    public IEnumerable<Panel> GetPanelsWithPanelPageByOrganization(string organizationEmail)
    {
        return _repository.ReadPanelsWithPanelPageByOrganization(organizationEmail);
    }

    public void UpdatePanel(Panel panel)
    {   
        _repository.UpdatePanel(panel);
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
    
    public AdminPlatform GetAdminPlatformById(long adminPlatformId)
    {
        return _repository.ReadAdminPlatformById(adminPlatformId);
    }

    public Panel GetPanelsWithRecommendations(long id)
    {
        return _repository.ReadPanelsWithRecommendations(id);
    }
}