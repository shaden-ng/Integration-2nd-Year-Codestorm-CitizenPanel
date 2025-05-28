using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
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
        _context.Characteristics.Add(citizenCharacteristic);
        _context.SaveChanges();
    }

    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId)
    { 
        return _context.Invitations.Where(inv => inv.Candidate.Id == candidateId)
            .SelectMany(inv => inv.Candidate.Characteristics);
    }

    public Candidate UpdateCandidateCriteria(Candidate candidate)
    {
        _context.Candidates.Update(candidate);
        _context.SaveChanges();
        return candidate;
    }

    public CitizenCharacteristic ReadCharacteristic(string key, string value)
    {
        return _context.Characteristics.SingleOrDefault(c => c.CharacteristicKey == key && c.CharacteristicValue == value);    }
}