using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.ProcessPhaseTypeRepository
{
    public interface IProcessPhaseTypeRepository
    {
        ProcessPhaseType ReadProcessPhaseTypeById(int processPhaseTypeId);
        IEnumerable<ProcessPhaseType> ReadAllProcessPhaseTypes();
    }
}
