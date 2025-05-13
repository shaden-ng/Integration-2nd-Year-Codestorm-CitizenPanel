using PanelApp.BL.Domain.selection;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.CriteriaRepository;

public class CriteriaRepository : ICriteriaRepository
{
    private readonly PanelAppDbContext _context;

    public CriteriaRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    public void CreatePanelCriteria(PanelCriteria panelCriteria)
    {
        _context.PanelCriteria.Add(panelCriteria);
        _context.SaveChanges();
    }

    public void CreateCitizenCharacteristics(CitizenCharacteristic citizenCharacteristic)
    {
        _context.Selections.Add(citizenCharacteristic);
        _context.SaveChanges();
    }

    public void DeleteEmptyValueCitizenCharacteristicsByKey(string citizenCharacteristicKey)
    {
        var citizenCharacteristicToRemove = _context.Selections.Single(cc =>
            cc.CharacteristicKey == citizenCharacteristicKey && cc.CharacteristicValue == null);
        
        _context.Selections.Remove(citizenCharacteristicToRemove);
        _context.SaveChanges();
    }
}