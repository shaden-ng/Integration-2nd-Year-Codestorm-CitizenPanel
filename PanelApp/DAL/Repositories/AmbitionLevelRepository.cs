using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;
using PanelApp.DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PanelApp.DAL.Repositories // Assuming a Repositories subfolder or adjust namespace as needed
{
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
        }

        public AmbitionLevel? ReadAmbitionLevelById(int ambitionLevelId)
        {
            return _context.AmbitionLevels
                           .Include(al => al.PhaseDetails)!
                           .ThenInclude(pd => pd.ProcessPhaseType)
                           .FirstOrDefault(al => al.Id == ambitionLevelId);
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
                           .OrderBy(al => al.MinScore) // Good to have a consistent order
                           .ToList();
        }

        public AmbitionLevel? ReadAmbitionLevelByScore(int score)
        {
            return _context.AmbitionLevels
                           .Include(al => al.PhaseDetails)!
                           .ThenInclude(pd => pd.ProcessPhaseType)
                           .FirstOrDefault(al => score >= al.MinScore && score <= al.MaxScore);
        }

        public void UpdateAmbitionLevel(AmbitionLevel ambitionLevel)
        {
            _context.AmbitionLevels.Update(ambitionLevel);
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
}
