using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.ProcessPhaseTypeRepository;

public class ProcessPhaseTypeRepository : IProcessPhaseTypeRepository
{
    private readonly PanelAppDbContext _context;

    public ProcessPhaseTypeRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    public ProcessPhaseType ReadProcessPhaseTypeById(int processPhaseTypeId)
    {
        return _context.ProcessPhaseTypes.Find(processPhaseTypeId);
    }

    public IEnumerable<ProcessPhaseType> ReadAllProcessPhaseTypes()
    {
        return _context.ProcessPhaseTypes.OrderBy(p => p.DisplayOrder).ToList();
    }
}