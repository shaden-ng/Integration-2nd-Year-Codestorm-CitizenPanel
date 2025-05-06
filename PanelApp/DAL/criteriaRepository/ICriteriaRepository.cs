using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.criteriaRepository;

public interface ICriteriaRepository
{
    public void CreatePanelCriteria(PanelCriteria panelCriteria);
}