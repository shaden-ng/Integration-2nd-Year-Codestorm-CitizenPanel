using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.InvitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(List<Criteria> criterias, bool crossed);
    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId);
    public Candidate ChangeCandidateCriteria(long candidateId, List<CitizenCharacteristic> unknownCharacteristics);
}