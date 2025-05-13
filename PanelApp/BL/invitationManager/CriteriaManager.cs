using PanelApp.BL.Domain.selection;
using PanelApp.BL.InvitationManager;
using PanelApp.DAL.CriteriaRepository;

namespace PanelApp.BL.InvitationManager;

public class CriteriaManager : ICriteriaManager
{
    private readonly ICriteriaRepository _criteriaRepository;

    public CriteriaManager(ICriteriaRepository criteriaRepository)
    {
        _criteriaRepository = criteriaRepository;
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
        ICollection<CitizenCharacteristic> citizenCharacteristics = new List<CitizenCharacteristic>();

        foreach (var criteria in criterias)
        {
            var optionsList = criteria.AnswerOptions.ToList();
            for (int i = 0; i < optionsList.Count; i++)
            {
                citizenCharacteristics.Add(new CitizenCharacteristic
                {
                    CharacteristicKey = criteria.CitizenCharacteristic.CharacteristicKey, 
                    CharacteristicValue = optionsList[i].Description
                });
                
            }
        }

        foreach (var cc in citizenCharacteristics)
        {
            _criteriaRepository.CreateCitizenCharacteristics(cc);
        }
        
        _criteriaRepository.CreatePanelCriteria(panelCriteria);
        
        foreach (var criteria in criterias)
        {
            _criteriaRepository.DeleteEmptyValueCitizenCharacteristicsByKey(criteria.CitizenCharacteristic.CharacteristicKey);
        }
        return panelCriteria;
    }
}