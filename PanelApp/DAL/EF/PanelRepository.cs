using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.DAL.EF;

public class PanelRepository: IPanelRepository
{
    private readonly PanelAppDbContext _context;

    public PanelRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    /*
     * Managing panels
     */
    public Panel UpdatePanel(Panel panel)
    {
        _context.Panels.Update(panel);
        _context.SaveChanges();
        return panel;
    }

    public void DeletePanel(long panelId)
    {
        Panel panel = _context.Panels.Find(panelId);
        
        _context.Panels.Remove(panel);
        _context.SaveChanges();
    }

    public void CreatePanel(Panel panel)
    {
        _context.Panels.Add(panel);
        _context.SaveChanges();
    }

    public Panel ReadPanelWithPanelManager(long panelId)
    {
        return _context.Panels.Include(p => p.PanelManager).Single(p => p.Id == panelId);
    }


    /*
     * Users
     */
    public IdentityUser ReadUserById(string userId)
    {
        // return _context.Users.Find(userId); 
        throw new NotImplementedException();
    }
}