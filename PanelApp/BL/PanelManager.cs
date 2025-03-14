using PanelApp.BL.Domain.user;
using PanelApp.DAL;

namespace PanelApp.BL;

public class PanelManager: IPanelManager
{
    private readonly IPanelRepository _repository;
    
    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }
    public void AddOrganizationWithUser(string userId)
    {
        var org = new Organization
        {
            OrganizationUser = _repository.ReadUser(userId),
            Population = 0,
            SubmancipalityAmount = 0,
            Selections = null,
            Panels = null,
            OrganizationAdmins = null,
            Surveys = null,
        };
        //TODO: Add validation
        _repository.CreateOrganization(org);

    }

}