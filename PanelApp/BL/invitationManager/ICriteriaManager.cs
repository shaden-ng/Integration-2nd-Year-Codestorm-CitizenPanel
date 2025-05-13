using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.invitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(List<Criteria> criterias, bool crossed);
}