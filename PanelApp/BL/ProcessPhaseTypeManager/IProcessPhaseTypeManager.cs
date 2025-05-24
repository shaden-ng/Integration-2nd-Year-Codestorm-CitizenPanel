using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.ProcessPhaseTypeManager
{
    public interface IProcessPhaseTypeManager
    {
        IEnumerable<ProcessPhaseType> GetAllProcessPhaseTypes();
        ProcessPhaseType GetProcessPhaseTypeById(int id);
    }
}
