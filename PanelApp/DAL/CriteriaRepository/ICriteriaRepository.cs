using PanelApp.BL.Domain.Selection;

namespace PanelApp.DAL.CriteriaRepository;

public interface ICriteriaRepository
{
    public void CreatePanelCriteria(PanelCriteria panelCriteria);
}