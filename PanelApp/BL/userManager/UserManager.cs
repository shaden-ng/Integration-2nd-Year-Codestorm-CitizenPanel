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

    public Candidate GetCandidate(long id)
    {
        return _userRepository.ReadCandidate(id);
    }
    
    public Candidate AddCandidate(long id)
    {
        var candidate = _userRepository.ReadCandidate(id);
        
        var criteria = Enum.GetName(typeof(SurveyType), candidate.Id) ?? "Onbekend";

        var cand = new Candidate
        {
            Name = new FullName
            {
                FirstName = candidate.Name.FirstName,
                LastName = candidate.Name.LastName
            },
            Email = candidate.Email,
            DateOfBirth = candidate.DateOfBirth,
            Gender = candidate.Gender,
            Municipality = candidate.Municipality,
            Criteria = criteria
            
        };

        _userRepository.CreateCandidate(cand);
        return cand;
    }
    
    public IEnumerable<Candidate> GetAllCandidates()
    {
        return _userRepository.ReadAllCandidates();
    }
    
    public IEnumerable<Candidate> GetAllCandidatesWithName()
    {
        return _userRepository.ReadAllCandidatesWithName();
    }

    public void UpdateCandidate(Candidate candidate, string securityCode)
    {
        candidate.AccessCode = securityCode;
        _userRepository.UpdateCandidate(candidate, securityCode);
    }

    public PanelMember GetPanelMember(long id)
    {
        return _userRepository.ReadPanelMember(id);
    }

    public IEnumerable<Candidate> GetCandidatesByCharacteristics(Dictionary<string, string> characteristics)
    {
        return _userRepository.ReadCandidatesByCharacteristics(characteristics);
    }
}