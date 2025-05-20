using System;
using System.Collections.Generic;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.UserRepository;

namespace PanelApp.BL.UserManager;

public class UserManager: IUserManager
{
    private readonly IUserRepository _userRepository;

    public UserManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Candidate GetCandidateById(long id)
    {
        return _userRepository.ReadCandidate(id);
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
            Gender = candidate.Gender,
            Municipality = candidate.Municipality,
            // Characteristics = 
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
        candidate.AccessCode.Url = securityCode;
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
    
    public Admin GetCurrentAdmin()
    {
        return _userRepository.ReadCurrentAdmin(null);
    }

    public AdminPlatform GetAdminPlatform(long adminPlatformId)
    {
        return _userRepository.ReadAdminPlatform(adminPlatformId);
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