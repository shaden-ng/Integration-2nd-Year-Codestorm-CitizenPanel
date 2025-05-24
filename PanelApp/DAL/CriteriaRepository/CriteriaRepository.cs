using PanelApp.BL.Domain.Selection;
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
}