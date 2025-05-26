using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.DAL.ProcessPhaseTypeRepository
{
    public interface IProcessPhaseTypeRepository
    {
        ProcessPhaseType ReadProcessPhaseTypeById(int processPhaseTypeId);
        IEnumerable<ProcessPhaseType> ReadAllProcessPhaseTypes();
    }
}
