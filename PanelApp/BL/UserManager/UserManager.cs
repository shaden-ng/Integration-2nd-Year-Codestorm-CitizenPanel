using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
using PanelApp.DAL.UserRepository;

namespace PanelApp.BL.UserManager;

public class UserManager : IUserManager
{
    private readonly IUserRepository _userRepository;

    public UserManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Candidate GetCandidate(long id)
    {
        return _userRepository.ReadCandidate(id);
    }

    public Candidate GetCandidateWithCharacteristics(long id)
    {
        return _userRepository.ReadCandidateWithCharacteristics(id);
    }

    public Candidate AddCandidate(long id)
    {
        var candidate = _userRepository.ReadCandidate(id);

        var criteria = Enum.GetName(typeof(SurveyType), candidate.Id);

        var cand = new Candidate
        {
            Name = new FullName
            {
                FirstName = candidate.Name.FirstName,
                LastName = candidate.Name.LastName
            },
            Email = candidate.Email,
            DateOfBirth = candidate.DateOfBirth,
            // Gender = candidate.Gender,
            Municipality = candidate.Municipality,
            //Characteristics = 
        };

        _userRepository.CreateCandidate(cand);
        return cand;
    }

    public IEnumerable<Candidate> GetAllCandidates()
    {
        return _userRepository.ReadAllCandidates();
    }

    public IEnumerable<Candidate> GetAllCandidatesWithNameAndCharacteristics()
    {
        return _userRepository.ReadAllCandidatesWithNameAndCharacteristics();
    }

    public void UpdateCandidate(Candidate candidate, string securityCode)
    {
        candidate.SecurityCode = securityCode;
        _userRepository.UpdateCandidate(candidate);
    }

    public PanelMember GetPanelMember(long id)
    {
        return _userRepository.ReadPanelMember(id);
    }

    public IEnumerable<Candidate> GetCandidatesByCharacteristics(Dictionary<string, string> characteristics)
    {
        return _userRepository.ReadCandidatesByCharacteristics(characteristics);
    }

    public Admin GetCurrentAdmin()
    {
        return _userRepository.ReadCurrentAdmin(null);
    }

    public AdminPlatform GetAdminPlatform(long adminPlatformId)
    {
        return _userRepository.ReadAdminPlatform(adminPlatformId);
    }

    public PanelMember GetPanelMemberByEmail(string email)
    {
        return _userRepository.ReadPanelMemberByEmail(email);
    }

    public PanelMember AddPanelMember(Candidate candidate, Panel panel)
    {
        //TODO : Validation
        var panelMember = new PanelMember
        {
            Candidate = candidate,
            Username = candidate.Name.ToString() ?? ("").ToLower(),
            Panel = panel
        };
        _userRepository.CreatePanelMember(panelMember);
        return panelMember;
    }
}