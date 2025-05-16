using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;
using PanelApp.DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PanelApp.DAL.Repositories // Assuming a Repositories subfolder or adjust namespace as needed
{
    public class ProcessPhaseTypeRepository : IProcessPhaseTypeRepository
    {
        private readonly PanelAppDbContext _context;

        public ProcessPhaseTypeRepository(PanelAppDbContext context)
        {
            _context = context;
        }

        public ProcessPhaseType CreateProcessPhaseType(ProcessPhaseType processPhaseType)
        {
            _context.ProcessPhaseTypes.Add(processPhaseType);
            _context.SaveChanges();
            return processPhaseType;
        }

        public ProcessPhaseType? ReadProcessPhaseTypeById(int processPhaseTypeId)
        {
            return _context.ProcessPhaseTypes.Find(processPhaseTypeId);
        }

        public IEnumerable<ProcessPhaseType> ReadAllProcessPhaseTypes()
        {
            return _context.ProcessPhaseTypes.OrderBy(p => p.DisplayOrder).ToList();
        }

        public void UpdateProcessPhaseType(ProcessPhaseType processPhaseType)
        {
            _context.ProcessPhaseTypes.Update(processPhaseType);
            _context.SaveChanges();
        }

        public void DeleteProcessPhaseType(int processPhaseTypeId)
        {
            var processPhaseType = _context.ProcessPhaseTypes.Find(processPhaseTypeId);
            if (processPhaseType != null)
            {
                _context.ProcessPhaseTypes.Remove(processPhaseType);
                _context.SaveChanges();
            }
        }
    }
}
