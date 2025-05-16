using PanelApp.BL.Domain.suggestion;
using System.Collections.Generic;

namespace PanelApp.DAL.Interfaces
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
        // ProcessPhaseDetails are typically managed via AmbitionLevel
        // ProcessPhaseDetail CreateProcessPhaseDetail(ProcessPhaseDetail detail);
        // void UpdateProcessPhaseDetail(ProcessPhaseDetail detail);
        // void DeleteProcessPhaseDetail(int detailId);
    }
}
