using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL;

public interface IPanelRepository
{
    public void CreateOrganization(Organization organization);
    
    //Users
    public IdentityUser ReadUser(string userId);

}