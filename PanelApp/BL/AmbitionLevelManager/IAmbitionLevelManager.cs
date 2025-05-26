using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.AmbitionLevelManager
{
    public interface IAmbitionLevelManager
    {
        IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails();
        AmbitionLevel GetAmbitionLevelByIdWithDetails(int id);
        AmbitionLevel AddAmbitionLevel(AmbitionLevel ambitionLevel);
        void UpdateAmbitionLevel(AmbitionLevel ambitionLevel);
        void DeleteAmbitionLevel(int id);
        bool AmbitionLevelExists(int id);
        IEnumerable<ProcessPhaseType> GetAllProcessPhaseTypes();
    }
}
