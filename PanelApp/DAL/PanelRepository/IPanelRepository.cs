using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User.Role;
namespace PanelApp.DAL.PanelRepository;
using PanelApp.BL.Domain.Selection;

public interface IPanelRepository
{
    /*
     * Managing panels
     */
    public Panel UpdatePanel(Panel panel);
    void DeletePanel(long panelId);
    public void CreatePanel(Panel panel);
    public Panel ReadPanelWithPanelManager(long panelId);
    public IEnumerable<Panel> ReadAllPanelsWithPanelPage();
    public Panel ReadPanelWithPanelPage(long id);
    public Panel ReadPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(long id);
    public Panel ReadPanel(long panelId);
    public IEnumerable<Panel> ReadPanelsWithPanelPageByOrganization(string organizationEmail);

    /*
     * Users
     */
    public IdentityUser ReadUserById(string userId);
    
    /*
     * Organizations
     */
    public Organization ReadOrgByUserName(string userId);
    public void CreateOrg(Organization organization);
    Task CreateOrganizationAsync(Organization organization);
    
    /*
     * AdminPlatforms
     */
    public AdminPlatform ReadAdminPlatform(long adminPlatformId);
    public Panel ReadPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(long id);
    public IEnumerable<Meeting> ReadPanelMeetings(long id);
    public Panel ReadPanelWithPanelCriteria(long id);
    
    public Panel ReadPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(long id);
    public Panel ReadPanelWithReservees(long id);

    public IEnumerable<Candidate> ReadPanelReservees(long id);
    public IEnumerable<Meeting> ReadPanelMeetings(int id);
    public IEnumerable<CitizenCharacteristic> ReadKnownCharacteristicsByPanel(long panelId);
    public IEnumerable<CitizenCharacteristic> ReadUnknownCharacteristicsByPanel(long panelId);
}
