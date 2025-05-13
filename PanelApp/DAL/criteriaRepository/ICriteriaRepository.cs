using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.CriteriaRepository;

public interface ICriteriaRepository
{
    public void CreatePanelCriteria(PanelCriteria panelCriteria);
    public void CreateCitizenCharacteristics(CitizenCharacteristic citizenCharacteristic);
    public void DeleteEmptyValueCitizenCharacteristicsByKey(string citizenCharacteristicsKey);
}