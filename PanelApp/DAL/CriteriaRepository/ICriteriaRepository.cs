using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.CriteriaRepository;

public interface ICriteriaRepository
{
    public void CreatePanelCriteria(PanelCriteria panelCriteria);
}