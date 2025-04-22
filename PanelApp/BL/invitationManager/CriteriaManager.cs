using PanelApp.BL.Domain.selection;
using PanelApp.DAL.criteriaRepository;

namespace PanelApp.BL.invitationManager;

public class CriteriaManager : ICriteriaManager
{
    private readonly ICriteriaRepository _criteriaRepository;

    public CriteriaManager(ICriteriaRepository criteriaRepository)
    {
        _criteriaRepository = criteriaRepository;
    }

    public PanelCriteria AddPanelCriteria(ICollection<Criteria> criterias, bool crossed/*, int target*/)
    {
        PanelCriteria panelCriteria = new PanelCriteria
        {
            Criterias = criterias,
            Crossed = crossed,
            // Target = target,
            // CurrentAmount = 0
        };
        
        //TODO validation
        // TODO SCHERM MAKEN
        
        _criteriaRepository.CreatePanelCriteria(panelCriteria);
        return panelCriteria;
    }
}