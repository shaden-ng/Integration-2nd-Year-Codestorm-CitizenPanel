using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.InvitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(ICollection<Criteria> criterias, bool crossed);
}