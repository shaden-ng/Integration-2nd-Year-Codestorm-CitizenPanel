using PanelApp.BL.Domain.suggestion;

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
    void AddPhaseDetail(ProcessPhaseDetail phaseDetail);
    void UpdatePhaseDetail(ProcessPhaseDetail phaseDetail);
    void RemovePhaseDetail(ProcessPhaseDetail phaseDetail);
    void SaveChanges();
}
