using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.EF;

public class PanelRepository: IPanelRepository
{
    
    private readonly PanelAppDbContext _context;

    public PanelRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    //Organizations
    public void CreateOrganization(Organization organization)
    {
        _context.Organizations.Add(organization);
        _context.SaveChanges();
    }
    
    //Users
    public IdentityUser ReadUser(string userId)
    {
        return _context.Users
            .Find(userId);
    }
}