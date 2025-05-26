using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;

namespace PanelApp.DAL.CriteriaRepository;

public interface ICriteriaRepository
{
    public void CreatePanelCriteria(PanelCriteria panelCriteria);
    public void CreateCitizenCharacteristics(CitizenCharacteristic citizenCharacteristic);
    // public void DeleteEmptyValueCitizenCharacteristicsByKey(string citizenCharacteristicsKey);
    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId);
    public Candidate UpdateCandidateCriteria(Candidate candidate);
    
    public CitizenCharacteristic ReadCharacteristic(string key, string value);
}