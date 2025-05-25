using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.SurveyRepository;

public class SurveyRepository : ISurveyRepository
{
    private readonly PanelAppDbContext _context;

    public SurveyRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    public void Create(Survey survey)
    {
        _context.Surveys.Add(survey);
        _context.SaveChanges();
    }

    public Survey GetById(long id)
    {
        return _context.Surveys
            .Include(s => s.Panel)
            .Include(s => s.Organization)
            .Include(s => s.PanelMembers)
            .SingleOrDefault(s => s.Id == id);
    }

    public IEnumerable<Survey> GetByPanelId(long panelId)
    {
        return _context.Surveys
            .Include(s => s.Panel)
            .Include(s => s.Organization)
            .Include(s => s.PanelMembers)
            .Where(s => s.Panel.Id == panelId)
            .ToList();
    }

    public IEnumerable<Survey> GetByOrganizationId(long organizationId)
    {
        return _context.Surveys
            .Include(s => s.Panel)
            .Include(s => s.Organization)
            .Include(s => s.PanelMembers)
            .Where(s => s.Organization.Id == organizationId)
            .ToList();
    }

    public void Update(Survey survey)
    {
        _context.Surveys.Update(survey);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var survey = _context.Surveys.Find(id);
        if (survey != null)
        {
            _context.Surveys.Remove(survey);
            _context.SaveChanges();
        }
    }
}
