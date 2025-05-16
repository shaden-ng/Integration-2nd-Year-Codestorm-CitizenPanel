using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.AmbitionLevelRepository;
using PanelApp.BL.ProcessPhaseTypeManager;

namespace PanelApp.BL.AmbitionLevelManager;
public class AmbitionLevelManager : IAmbitionLevelManager
{
    private readonly IAmbitionLevelRepository _ambitionLevelRepository;
    private readonly IProcessPhaseTypeManager _processPhaseTypeManager;

    public AmbitionLevelManager(IAmbitionLevelRepository ambitionLevelRepository, IProcessPhaseTypeManager processPhaseTypeManager)
    {
        _ambitionLevelRepository = ambitionLevelRepository;
        _processPhaseTypeManager = processPhaseTypeManager;
    }

    public IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails()
    {
        return _ambitionLevelRepository.ReadAllAmbitionLevelsWithDetails();
    }

    public AmbitionLevel GetAmbitionLevelByIdWithDetails(int id)
    {
        return _ambitionLevelRepository.ReadAmbitionLevelById(id);
    }

    public AmbitionLevel AddAmbitionLevel(AmbitionLevel ambitionLevel)
    {
        if (ambitionLevel.MinScore >= ambitionLevel.MaxScore)
        {
            throw new ArgumentException("MinScore must be less than MaxScore.");
        }
        
        if (ambitionLevel.PhaseDetails != null)
        {
            foreach (var detail in ambitionLevel.PhaseDetails)
            {
                if (_processPhaseTypeManager.GetProcessPhaseTypeById(detail.ProcessPhaseTypeId) == null)
                {
                    throw new ArgumentException($"Invalid ProcessPhaseTypeId: {detail.ProcessPhaseTypeId}");
                }
            }
        }
        return _ambitionLevelRepository.CreateAmbitionLevel(ambitionLevel);
    }

    public void UpdateAmbitionLevel(AmbitionLevel updatedAmbitionLevel)
    {
        if (updatedAmbitionLevel.MinScore >= updatedAmbitionLevel.MaxScore)
        {
            throw new ArgumentException("MinScore must be less than MaxScore.");
        }
        
        var existingAmbitionLevel = _ambitionLevelRepository.ReadAmbitionLevelById(updatedAmbitionLevel.Id);
        if (existingAmbitionLevel == null)
        {
            throw new KeyNotFoundException($"AmbitionLevel with ID {updatedAmbitionLevel.Id} not found");
        }

        // Update basic properties
        existingAmbitionLevel.Name = updatedAmbitionLevel.Name;
        existingAmbitionLevel.MinScore = updatedAmbitionLevel.MinScore;
        existingAmbitionLevel.MaxScore = updatedAmbitionLevel.MaxScore;

        // Handle phase details
        SynchronizePhaseDetails(existingAmbitionLevel, updatedAmbitionLevel.PhaseDetails?.ToList() ?? new List<ProcessPhaseDetail>());
        
        // Save the updated AmbitionLevel
        _ambitionLevelRepository.UpdateAmbitionLevel(existingAmbitionLevel);
        _ambitionLevelRepository.SaveChanges(); // Add this line to persist all changes
    }

    private void SynchronizePhaseDetails(AmbitionLevel existingAmbitionLevel, List<ProcessPhaseDetail> updatedPhaseDetails)
    {
        if (existingAmbitionLevel.PhaseDetails == null)
        {
            existingAmbitionLevel.PhaseDetails = new List<ProcessPhaseDetail>();
        }
        
        var existingPhaseDetailsById = existingAmbitionLevel.PhaseDetails
            .ToDictionary(pd => pd.Id);
        
        var updatedPhaseDetailIds = updatedPhaseDetails
            .Where(pd => pd.Id != 0)
            .Select(pd => pd.Id)
            .ToHashSet();
        
        var existingPhaseDetailsList = existingAmbitionLevel.PhaseDetails.ToList();
        
        // Find phase details to remove
        var phaseDetailsToRemove = existingPhaseDetailsList
            .Where(pd => !updatedPhaseDetailIds.Contains(pd.Id))
            .ToList();
        
        // Remove them from database
        foreach (var phaseDetail in phaseDetailsToRemove)
        {
            System.Diagnostics.Debug.WriteLine($"Removing phase detail with ID: {phaseDetail.Id}");
            _ambitionLevelRepository.RemovePhaseDetail(phaseDetail);
        }
        
        // Process all updated and new phase details
        var phaseDetailsToKeep = new List<ProcessPhaseDetail>();
        
        foreach (var updatedPhaseDetail in updatedPhaseDetails)
        {
            // Skip entries with invalid phase type IDs
            if (_processPhaseTypeManager.GetProcessPhaseTypeById(updatedPhaseDetail.ProcessPhaseTypeId) == null)
            {
                System.Diagnostics.Debug.WriteLine($"Skipping invalid phase type ID: {updatedPhaseDetail.ProcessPhaseTypeId}");
                continue;
            }
            
            if (updatedPhaseDetail.Id != 0 && existingPhaseDetailsById.ContainsKey(updatedPhaseDetail.Id))
            {
                // Update existing phase detail
                var existingPhaseDetail = existingPhaseDetailsById[updatedPhaseDetail.Id];
                existingPhaseDetail.ProcessPhaseTypeId = updatedPhaseDetail.ProcessPhaseTypeId;
                existingPhaseDetail.Description = updatedPhaseDetail.Description ?? "";
                existingPhaseDetail.EstimatedBudget = updatedPhaseDetail.EstimatedBudget;
                existingPhaseDetail.PlatformFeatureLinks = updatedPhaseDetail.PlatformFeatureLinks ?? "[]";
                
                _ambitionLevelRepository.UpdatePhaseDetail(existingPhaseDetail);
                phaseDetailsToKeep.Add(existingPhaseDetail);
                System.Diagnostics.Debug.WriteLine($"Updated phase detail with ID: {existingPhaseDetail.Id}");
            }
            else if (updatedPhaseDetail.Id == 0)
            {
                // Add new phase detail
                var newPhaseDetail = new ProcessPhaseDetail
                {
                    ProcessPhaseTypeId = updatedPhaseDetail.ProcessPhaseTypeId,
                    Description = updatedPhaseDetail.Description ?? "",
                    EstimatedBudget = updatedPhaseDetail.EstimatedBudget,
                    PlatformFeatureLinks = updatedPhaseDetail.PlatformFeatureLinks ?? "[]",
                    AmbitionLevelId = existingAmbitionLevel.Id
                };
                
                _ambitionLevelRepository.AddPhaseDetail(newPhaseDetail);
                phaseDetailsToKeep.Add(newPhaseDetail);
                System.Diagnostics.Debug.WriteLine($"Added new phase detail, received ID: {newPhaseDetail.Id}");
            }
        }
        existingAmbitionLevel.PhaseDetails = phaseDetailsToKeep;
    }

    public void DeleteAmbitionLevel(int id)
    {
        _ambitionLevelRepository.DeleteAmbitionLevel(id);
    }

    public bool AmbitionLevelExists(int id)
    {
        return _ambitionLevelRepository.ReadAmbitionLevelById(id) != null;
    }

    public IEnumerable<ProcessPhaseType> GetAllProcessPhaseTypes()
    {
        return _processPhaseTypeManager.GetAllProcessPhaseTypes();
    }
}
