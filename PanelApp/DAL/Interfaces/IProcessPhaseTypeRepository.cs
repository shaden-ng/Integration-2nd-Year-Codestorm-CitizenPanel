using PanelApp.BL.Domain.suggestion;
using System.Collections.Generic;

namespace PanelApp.DAL.Interfaces
{
    public interface IProcessPhaseTypeRepository
    {
        ProcessPhaseType CreateProcessPhaseType(ProcessPhaseType processPhaseType);
        ProcessPhaseType ReadProcessPhaseTypeById(int processPhaseTypeId);
        IEnumerable<ProcessPhaseType> ReadAllProcessPhaseTypes();
        void UpdateProcessPhaseType(ProcessPhaseType processPhaseType);
        void DeleteProcessPhaseType(int processPhaseTypeId);
    }
}
