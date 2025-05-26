using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.UserManager;
using PanelApp.DAL.CriteriaRepository;

namespace PanelApp.BL.InvitationManager;

public class CriteriaManager : ICriteriaManager
{
    private readonly ICriteriaRepository _criteriaRepository;
    private readonly IUserManager _userManager;

    public CriteriaManager(ICriteriaRepository criteriaRepository, IUserManager userManager)
    {
        _criteriaRepository = criteriaRepository;
        _userManager = userManager;
    }

    // public ICollection<PanelCriteria> AddPanelCriteria(ICollection<Criteria> criterias, bool crossed/*, int target*/)
    // {
    //     List<PanelCriteria> panelCriteria = new List<PanelCriteria>();
    //
    //     foreach (var criteria in criterias)
    //     {
    //         PanelCriteria panelCrit = new PanelCriteria
    //         {
    //             Criterias = criterias,
    //             Crossed = crossed,
    //             // Target = target,
    //             // CurrentAmount = 0
    //         };
    //     
    //         //TODO validation
    //         _criteriaRepository.CreatePanelCriteria(panelCriteria);
    //     }
    //     
    //     return panelCriteria;
    // }


    public PanelCriteria AddPanelCriteria(List<Criteria> criterias, bool crossed)
    {
        PanelCriteria panelCriteria = new PanelCriteria
        {
            Crossed = crossed,
            Criterias = criterias
        };

        foreach (var criteria in criterias)
        {
            foreach (var answerOption in criteria.AnswerOptions)
            {
                var citizenCharacteristic = new CitizenCharacteristic
                {
                    CharacteristicKey = criteria.CriteriaDescription.ToUpper(),
                    CharacteristicValue = answerOption.Description.ToUpper()
                };

                // Link it to the current criteria
                criteria.CitizenCharacteristic.Add(citizenCharacteristic);
            }
        }

        _criteriaRepository.CreatePanelCriteria(panelCriteria);
        return panelCriteria;
    }

    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId)
    {
        return _criteriaRepository.GetKnownCharacterics(candidateId);
    }

    public Candidate ChangeCandidateCriteria(long candidateId, List<CitizenCharacteristic> unknownCharacteristics)
    {
        Candidate outdatedCandidate = _userManager.GetCandidate(candidateId);
        
        foreach (var charToLink in unknownCharacteristics)
        {
            var existingChar = _criteriaRepository.ReadCharacteristic(charToLink.CharacteristicKey, charToLink.CharacteristicValue);
            outdatedCandidate.Characteristics.Add(existingChar);
        }
        
        return _criteriaRepository.UpdateCandidateCriteria(outdatedCandidate);
    }
}