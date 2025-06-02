using System.Collections;
using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
using PanelApp.DAL.PanelRepository;
using PanelApp.BL.Domain.User.Role;
using SQLitePCL;

namespace PanelApp.BL.PanelManager;

public class PanelManager : IPanelManager
{
    private readonly IPanelRepository _repository;

    public PanelManager(IPanelRepository repository)
    {
        _repository = repository;
    }

    public Panel AddPanel(string name, string description, int size, string logo, Organization organization,
        PanelCriteria panelCriteria)
    {
        Panel panel = new Panel
        {
            Name = name,
            Description = description,
            Size = size,
            Logo = logo,
            PanelManager = organization,
            PanelCriteria = panelCriteria
        };

        ValidationContext vc = new ValidationContext(panel);
        List<ValidationResult> result = new List<ValidationResult>();

        bool isOk = Validator.TryValidateObject(panel, vc, result, validateAllProperties: true);
        if (!isOk)
        {
            string errorMessage = "";
            foreach (ValidationResult vr in result)
            {
                errorMessage += vr.ErrorMessage + "\n";
            }

            throw new ValidationException(errorMessage);
        }

        _repository.CreatePanel(panel);
        return panel;
    }

    public void RemovePanel(long panelId)
    {
        var panel = _repository.ReadPanelsWithDetails(panelId);
        _repository.DeletePanel(panel);
    }

    public Panel UpdatePanel(long id, string name, string description, int size, string logo)
    {
        var editPanel = GetPanelWithPanelManager(id);

        editPanel.Name = name;
        editPanel.Description = description;
        editPanel.Size = size;
        editPanel.Logo = logo;

        _repository.UpdatePanel(editPanel);
        return editPanel;
    }

    public Panel UpdatePanel(Panel panel)
    {
        _repository.UpdatePanel(panel);
        return panel;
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
        return _repository.ReadPanelWithPanelPage(panelId);
    }

    public Panel GetPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(long id)
    {
        return _repository.ReadPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(id);
    }

    public Panel GetPanel(long panelId)
    {
        return _repository.ReadPanel(panelId);
    }

    public IEnumerable<Panel> GetPanelsWithPanelPageByOrganization(string organizationEmail)
    {
        return _repository.ReadPanelsWithPanelPageByOrganization(organizationEmail);
    }

    public Organization GetOrgByUsername(string userId)
    {
        return _repository.ReadOrgByUserName(userId);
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

    public async Task AddOrganizationAsync(string userName, string name, string population, string numberOfProvinces,
        string identityUserId,
        string email, long adminPlatformId)
    {
        var organization = new Organization
        {
            Username = userName,
            OrganizationName = name,
            Population = population,
            SubmancipalityAmount = numberOfProvinces,
            IdentityUserId = identityUserId,
            Email = email,
            AdminPlatformId = adminPlatformId
        };

        await _repository.CreateOrganizationAsync(organization);
    }

    public AdminPlatform GetAdminPlatform(long adminPlatformId)
    {
        return _repository.ReadAdminPlatform(adminPlatformId);
    }

    public Panel GetPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(long id)
    {
        return _repository.ReadPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(id);
    }

    public Panel GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(long id)
    {
        return _repository.ReadPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(id);
    }
    
    public Panel GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristicsAndPanelManager(long id)
    {
        return _repository.ReadPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristicsAndPanelManager(id);
    }

    public IEnumerable<Meeting> GetPanelMeetings(long id)
    {
        return _repository.ReadPanelMeetings(id);
    }

    public Panel GetPanelWithReserveesAndCriteria(long id)
    {
        return _repository.ReadPanelWithReserveesAndCriteria(id);
    }

    public IEnumerable<Candidate> GetPanelReservees(long id)
    {
        return _repository.ReadPanelReservees(id);
    }

    public IEnumerable<CitizenCharacteristic> GetKnownCharacteristicsByPanel(long panelId)
    {
        return _repository.ReadKnownCharacteristicsByPanel(panelId);
    }

    public IEnumerable<CitizenCharacteristic> GetUnknownCharacteristicsByPanel(long panelId)
    {
        return _repository.ReadUnknownCharacteristicsByPanel(panelId);
    }

    public Panel GetPanelWithReserveesAndMembersWithCharacteristics(long panelId)
    {
        return _repository.ReadPanelWithReserveesAndMembersWithCharacteristics(panelId);
    }

    public void AddCandidateToReservees(Candidate candidate, Panel panel)
    {
        panel.ReserveesList.Add(candidate);
        _repository.UpdatePanel(panel);
    }
    
    public Panel GetPanelWithMeeting(long panelId)
    {
        return _repository.ReadPanelWithMeeting(panelId);
    }

    public Meeting AddMeeting(long meetingId, string title, string description, DateTime meetingDate, Panel panel)
    {

        var meet = _repository.ReadPanelWithMeeting(meetingId);
        
        var meeting = new Meeting
        {
            Title = title,
            Description = description,
            MeetingDate = DateTime.SpecifyKind(meetingDate, DateTimeKind.Utc),
            Panel = meet
        };

        _repository.CreateMeeting(meeting);
        return meeting;
    }
}