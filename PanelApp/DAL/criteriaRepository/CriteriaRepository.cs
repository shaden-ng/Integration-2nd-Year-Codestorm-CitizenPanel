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
        _context.PanelCriterias.Add(panelCriteria);
        _context.SaveChanges();
    }
}