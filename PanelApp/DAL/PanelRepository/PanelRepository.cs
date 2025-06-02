using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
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

    public void DeletePanel(Panel panel)
    {
        _context.Panels.Remove(panel);
        _context.SaveChanges();
    }

    public Panel ReadPanelsWithDetails(long panelId)
    {
        return _context.Panels
            .Include(p => p.PanelManager) 
            .Include(p => p.PanelPage) 
            .Include(p => p.Surveys) 
            .Include(p => p.Members) 
            .Include(p => p.ReserveesList) 
            .ThenInclude(r => r.Characteristics) 
            .Include(p => p.PanelCriteria) 
            .ThenInclude(pc => pc.Criterias) 
            .ThenInclude(c => c.CitizenCharacteristic) 
            .Single(f => f.Id == panelId);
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
        return _context.Panels
            .Include(p => p.PanelPage).ToList();
    }
    
    
    /*
     * Users
     */

    public Panel ReadPanel(long panelId)
    {
        return _context.Panels
            .Include(p => p.PanelManager) // Include the Organization
            .Include(p => p.Surveys) // Include the Surveys
            .Include(p => p.Members) // Include the PanelMembers
            .SingleOrDefault(panel => panel.Id == panelId);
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

    public Panel ReadPanelWithPanelPage(long panelId)
    {
        return _context.Panels
            .Include(p => p.PanelPage)
            .Single(panel => panel.Id == panelId);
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

    public Panel ReadPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(long id)
    {
        return _context.Panels
            .Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .ThenInclude(c => c.CitizenCharacteristic)
            .Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .ThenInclude(c => c.AnswerOptions)
            .SingleOrDefault(panel => panel.Id == id);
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
    
    public Panel ReadPanelWithReserveesAndCriteria(long id)
    {
        return _context.Panels
            .Include(p => p.ReserveesList)
            .Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .Single(panel => panel.Id == id);
    }
    
    public IEnumerable<Candidate> ReadPanelReservees(long id)
    {
        var panel = ReadPanelWithReservees(id);
        return panel.ReserveesList;
    }


    public IEnumerable<CitizenCharacteristic> ReadKnownCharacteristicsByPanel(long panelId)
    {
        return _context.Panels
            .Where(p => p.Id == panelId)
            .SelectMany(p => p.PanelCriteria.Criterias)
            .Where(c => c.AskCandidate)
            .SelectMany(c => c.CitizenCharacteristic);
    }
    
    public IEnumerable<CitizenCharacteristic> ReadUnknownCharacteristicsByPanel(long panelId)
    {
        return _context.Panels
            .Where(p => p.Id == panelId)
            .SelectMany(p => p.PanelCriteria.Criterias)
            .Where(c => c.AskCandidate == false)
            .SelectMany(c => c.CitizenCharacteristic);
    }

    public Panel ReadPanelWithReserveesAndMembersWithCharacteristics(long panelId)
    {
        return _context.Panels
            .Include(p => p.ReserveesList)
            .ThenInclude(c => c.Characteristics)
            .Include(p => p.Members)
            .Single(p => p.Id == panelId);
    }

    public Panel ReadPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristicsAndPanelManager(long id)
    {
        return _context.Panels.Include(p => p.PanelCriteria)
            .ThenInclude(pc => pc.Criterias)
            .ThenInclude(c => c.CitizenCharacteristic)
            .Include(p=>p.ReserveesList)
            .ThenInclude(c => c.Characteristics)
            .Include(p => p.PanelManager)
            .Single(panel => panel.Id == id);
    }
    
    public Meeting CreateMeeting(Meeting meeting)
    {
        _context.Meetings.Add(meeting);
        _context.SaveChanges();
        return meeting;
    }
    
    public Panel ReadPanelWithMeeting(long panelId)
    {
        return _context.Panels
            .Include(pp => pp.PanelPage)
            .Include(p => p.Meetings)
            .ThenInclude(m => m.Files)
            .SingleOrDefault(m => m.Id == panelId);
    }
}