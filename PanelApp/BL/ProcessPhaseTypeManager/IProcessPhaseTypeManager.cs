using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.ProcessPhaseTypeManager
{
    public interface IProcessPhaseTypeManager
    {
        IEnumerable<ProcessPhaseType> GetAllProcessPhaseTypes();
        ProcessPhaseType GetProcessPhaseTypeById(int id);
    }
}
