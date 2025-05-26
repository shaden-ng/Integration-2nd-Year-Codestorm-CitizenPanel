using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.DAL.AmbitionLevelRepository;
public interface IAmbitionLevelRepository
{
    AmbitionLevel CreateAmbitionLevel(AmbitionLevel ambitionLevel);
    AmbitionLevel ReadAmbitionLevelById(int ambitionLevelId);
    IEnumerable<AmbitionLevel> ReadAllAmbitionLevelsWithDetails();
    AmbitionLevel ReadAmbitionLevelByScore(int score);
    void UpdateAmbitionLevel(AmbitionLevel ambitionLevel);
    void DeleteAmbitionLevel(int ambitionLevelId);
    
    // New methods for phase details
    void AddPhaseDetail(ProcessPhase phase);
    void UpdatePhaseDetail(ProcessPhase phase);
    void RemovePhaseDetail(ProcessPhase phase);
    void SaveChanges();
}
