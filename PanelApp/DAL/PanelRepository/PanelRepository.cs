using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.PanelRepository;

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
        return _context.Panels
            .Include(p => p.PanelManager)
            .Single(p => p.Id == panelId);
    }

    public IEnumerable<Panel> ReadAllPanelsWithPanelPage()
    {
        return _context.Panels.Include(p => p.PanelPage).ToList();
    }
    
    
    /*
     * Users
     */

    public Panel ReadPanel(long id)
    {
        return _context.Panels
            .Single(panel => panel.Id == id);
    }

    public IEnumerable<Panel> ReadPanelsWithPanelPageByOrganization(string organizationEmail)
    {
        return _context.Panels
            .Include(p => p.PanelPage)
            .Where(p => p.PanelManager.Username == organizationEmail)
            .ToList();
    }

    public IdentityUser ReadUserById(string userId)
    {
        // return _context.Users.Find(userId); 
        throw new NotImplementedException();
    }
    
    /*
     * Organizations
     */
    public Organization GetOrgByUsername(string userName)
    {
        Organization org = _context.Organizations.SingleOrDefault(org => org.Username == userName);

        if (org == null)
        {
            // CreateOrganization(); TODO
        }
        return org;
    }

    public void CreateOrganization(Organization organization)
    {
        _context.Organizations.Add(organization);
        _context.SaveChanges();
    }

    public Panel ReadPanelWithPanelPage(long id)
    {
        return _context.Panels
            .Include(p => p.PanelPage)
            .Single(panel => panel.Id == id);
    }

    public Panel ReadPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(long id)
    {
        return _context.Panels
            .Include(p => p.PanelPage)
            .ThenInclude(pp => pp.Recommendations)
            .ThenInclude(r => r.VoteOptions)
            .ThenInclude(vo => vo.Votes)
            .SingleOrDefault(panel => panel.Id == id);
    }
    
    public Organization ReadOrgByUserName(string userId)
    {
        return _context.Organizations
            .SingleOrDefault(org => org.Username == userId);
    }

    public void CreateOrg(Organization organization)
    {
        _context.Organizations.Add(organization);
        _context.SaveChanges();
    }

    public async Task CreateOrganizationAsync(Organization organization)
    {
        _context.Organizations.Add(organization);
        await _context.SaveChangesAsync();
    }

    public AdminPlatform ReadAdminPlatform(long adminPlatformId)
    {
        return _context.AdminPlatform
            .Single(adminPlatform => adminPlatform.Id == adminPlatformId);
    }
    
    public Panel ReadPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(long id)
    {
        return _context.Panels.Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .ThenInclude(c => c.CitizenCharacteristic)
            .Include(p=>p.ReserveesList)
            .ThenInclude(c => c.Characteristics)
            .Single(panel => panel.Id == id);
    }
    public Panel ReadPanelWithPanelCriteria(long id)
    {
        return _context.Panels.Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .ThenInclude(c => c.AnswerOptions)
            .Single(panel => panel.Id == id);
    }

    public IEnumerable<Meeting> ReadPanelMeetings(long id)
    {
        return _context.Meetings
            .Where(m => m.Panel == ReadPanel(id));
    }

    public Panel ReadPanelWithReservees(long id)
    {
        return _context.Panels
            .Include(p => p.ReserveesList)
            .Single(panel => panel.Id == id);
    }

    public IEnumerable<Candidate> ReadPanelReservees(long id)
    {
        var panel = ReadPanelWithReservees(id);
        return panel.ReserveesList;
    }

}