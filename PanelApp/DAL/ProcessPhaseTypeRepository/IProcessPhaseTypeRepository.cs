using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.ProcessPhaseTypeRepository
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
