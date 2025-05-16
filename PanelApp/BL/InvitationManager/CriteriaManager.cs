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


    public PanelCriteria AddPanelCriteria(ICollection<Criteria> criterias, bool crossed)
    {
        
        PanelCriteria panelCriteria = new PanelCriteria
        {
            Crossed = crossed,
            Criterias = criterias
        };
        
        _criteriaRepository.CreatePanelCriteria(panelCriteria);
        return panelCriteria;
    }
}