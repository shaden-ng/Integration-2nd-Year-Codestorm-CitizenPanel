using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.AmbitionLevelRepository;
public class AmbitionLevelRepository : IAmbitionLevelRepository
{
    private readonly PanelAppDbContext _context;

    public AmbitionLevelRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    public AmbitionLevel CreateAmbitionLevel(AmbitionLevel ambitionLevel)
    {
        _context.AmbitionLevels.Add(ambitionLevel);
        _context.SaveChanges();
        return ambitionLevel;
    }    public AmbitionLevel ReadAmbitionLevelById(int ambitionLevelId)
    {
        var result = _context.AmbitionLevels
                       .Include(al => al.PhaseDetails)!
                       .ThenInclude(pd => pd.ProcessPhaseType)
                       .FirstOrDefault(al => al.Id == ambitionLevelId);
        
        if (result != null)
        {
            var phaseDetailCount = result.PhaseDetails?.Count() ?? 0;
            
            if (phaseDetailCount == 0)
            {
                var directPhaseDetails = _context.Set<ProcessPhaseDetail>()
                    .Where(pd => pd.AmbitionLevelId == ambitionLevelId)
                    .Include(pd => pd.ProcessPhaseType)
                    .ToList();
                
                if (directPhaseDetails.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Repository: Found {directPhaseDetails.Count} phase details directly that weren't loaded with Include");
                    // If we found phase details directly, add them to the result
                    result.PhaseDetails = directPhaseDetails;
                }
            }
            
            System.Diagnostics.Debug.WriteLine($"Repository: ReadAmbitionLevelById({ambitionLevelId}) returned object with {result.PhaseDetails?.Count() ?? 0} phase details");
        }
        
        return result;
    }

    public IEnumerable<AmbitionLevel> ReadAllAmbitionLevels()
    {
        return _context.AmbitionLevels.ToList();
    }

    public IEnumerable<AmbitionLevel> ReadAllAmbitionLevelsWithDetails()
    {
        return _context.AmbitionLevels
                       .Include(al => al.PhaseDetails)!
                       .ThenInclude(pd => pd.ProcessPhaseType)
                       .OrderBy(al => al.MinScore)
                       .ToList();
    }

    public AmbitionLevel ReadAmbitionLevelByScore(int score)
    {
        return _context.AmbitionLevels
                       .Include(al => al.PhaseDetails)!
                       .ThenInclude(pd => pd.ProcessPhaseType)
                       .FirstOrDefault(al => score >= al.MinScore && score <= al.MaxScore);
    }    public void UpdateAmbitionLevel(AmbitionLevel ambitionLevel)
    {
        _context.Update(ambitionLevel);
        
        try
        {
            _context.SaveChanges();
            System.Diagnostics.Debug.WriteLine("Repository: UpdateAmbitionLevel - SaveChanges successful");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Repository: UpdateAmbitionLevel - SaveChanges failed: {ex.Message}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            throw;
        }
    }
    
    public void AddPhaseDetail(ProcessPhaseDetail phaseDetail)
    {
        _context.Add(phaseDetail);
        _context.SaveChanges();
    }

    public void UpdatePhaseDetail(ProcessPhaseDetail phaseDetail)
    {
        _context.Update(phaseDetail);
        _context.SaveChanges();
    }

    public void RemovePhaseDetail(ProcessPhaseDetail phaseDetail)
    {
        _context.Remove(phaseDetail);
        _context.SaveChanges();
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }

    public void DeleteAmbitionLevel(int ambitionLevelId)
    {
        var ambitionLevel = _context.AmbitionLevels.Find(ambitionLevelId);
        if (ambitionLevel != null)
        {
            _context.AmbitionLevels.Remove(ambitionLevel);
            _context.SaveChanges();
        }
    }
}
