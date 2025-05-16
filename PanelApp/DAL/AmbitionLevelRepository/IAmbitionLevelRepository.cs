using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.AmbitionLevelRepository
{
    public interface IAmbitionLevelRepository
    {
        AmbitionLevel CreateAmbitionLevel(AmbitionLevel ambitionLevel);
        AmbitionLevel ReadAmbitionLevelById(int ambitionLevelId);
        IEnumerable<AmbitionLevel> ReadAllAmbitionLevels();
        IEnumerable<AmbitionLevel> ReadAllAmbitionLevelsWithDetails();
        AmbitionLevel ReadAmbitionLevelByScore(int score);
        void UpdateAmbitionLevel(AmbitionLevel ambitionLevel);
        void DeleteAmbitionLevel(int ambitionLevelId);
    }
}
