using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.userRepository;

namespace PanelApp.BL.userManager;

public class UserManager: IUserManager
{
    private readonly IUserRepository _userRepository;

    public UserManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public PanelMember GetPanelMemberWithCandidateNameById(long id)
    {
        return _userRepository.ReadPanelMemberWithCandidateNameById(id);
    }
    
    public void AddPanelMemberAsCandidate(long panelMemberId)
    {
        var panelMember = _userRepository.ReadPanelMemberWithCandidateNameById(panelMemberId);
        
        // var criteria = Enum.GetName(typeof(SurveyType), panelMember.SurveyId) ?? "Onbekend";

        var candidate = new Candidate
        {
            
            Name = panelMember.Name,
            DateOfBirth = panelMember.DateOfBirth,
            // Age = DateTime.Now.Year - panelMember.DateOfBirth.Year,
            Gender = panelMember.Gender,
            Location = panelMember.Municipality,
            // Criteria = criteria
        };

        _userRepository.AddCandidate(candidate);
    }


    public IEnumerable<Candidate> GetAllCandidates()
    {
        return _userRepository.ReadAllCandidates();
    }
}