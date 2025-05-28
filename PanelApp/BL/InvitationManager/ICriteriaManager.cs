using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.InvitationManager;

public interface ICriteriaManager
{
    public PanelCriteria AddPanelCriteria(List<Criteria> criterias);
    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId);
    public Candidate ChangeCandidateCriteria(long candidateId, List<CitizenCharacteristic> unknownCharacteristics);
    public void AddCharacteristicToCriteria(Criteria criteria, string key, string value);
    public IEnumerable<Criteria> CrossCriteriaCharacteristics(List<Criteria> criterias);



}