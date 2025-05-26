using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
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

    public PanelMember GetPanelMemberByUserName(string userName)
    {
        if (string.IsNullOrEmpty(userName)) return null;

        var user = _userRepository.ReadUserByUserName(userName);
        if (user == null) return null;

        return _userRepository.ReadPanelMemberByUserId(user.Id);
    }
}