using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.InvitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(ICollection<Criteria> criterias, bool crossed);
}