using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.invitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(ICollection<Criteria> criterias, bool crossed/*, int target*/);
}