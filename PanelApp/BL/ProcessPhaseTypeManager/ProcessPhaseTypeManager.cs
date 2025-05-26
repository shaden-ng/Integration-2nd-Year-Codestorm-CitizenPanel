using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.ProcessPhaseTypeRepository;

namespace PanelApp.BL.ProcessPhaseTypeManager;
public class ProcessPhaseTypeManager : IProcessPhaseTypeManager
{
    private readonly IProcessPhaseTypeRepository _processPhaseTypeRepository;

    public ProcessPhaseTypeManager(IProcessPhaseTypeRepository processPhaseTypeRepository)
    {
        _processPhaseTypeRepository = processPhaseTypeRepository;
    }

    public IEnumerable<ProcessPhaseType> GetAllProcessPhaseTypes()
    {
        return _processPhaseTypeRepository.ReadAllProcessPhaseTypes();
    }

    public ProcessPhaseType GetProcessPhaseTypeById(int id)
    {
        return _processPhaseTypeRepository.ReadProcessPhaseTypeById(id);
    }
}
