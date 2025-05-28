using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanelApp.BL.AmbitionLevelManager;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.Suggestion;
using PanelApp.UI.Web.Models.Dto.Suggestion.AmbitionLevel;
using PanelApp.UI.Web.Models.Dto.Suggestion.ProcessPhase;

namespace PanelApp.UI.Web.Controllers.Suggestion
{
    [Authorize(Roles = "admin")]
    public class AmbitionLevelController : Controller
    {
        private readonly IAmbitionLevelManager _ambitionLevelManager;

        public AmbitionLevelController(IAmbitionLevelManager ambitionLevelManager) 
        {
            _ambitionLevelManager = ambitionLevelManager;
        }

        // GET: AmbitionLevel
        public IActionResult Index()
        {
            var ambitionLevels = _ambitionLevelManager.GetAllAmbitionLevelsWithDetails();
            var ambitionLevelDtos = ambitionLevels.Select(al => new AmbitionLevelDto
            {
                Id = al.Id,
                Name = al.Name,
                MinScore = al.MinScore,
                MaxScore = al.MaxScore,
                PhaseDetailsCount = al.PhaseDetails?.Count() ?? 0
            }).ToList();

            return View(ambitionLevelDtos);
        }  
        public IActionResult Details(int id)
        {
            var ambitionLevel = _ambitionLevelManager.GetAmbitionLevelByIdWithDetails(id); 
            if (ambitionLevel == null)
            {
                return NotFound();
            }
            
            if (ambitionLevel.PhaseDetails != null)
            {
                foreach (var pd in ambitionLevel.PhaseDetails)
                {
                    System.Diagnostics.Debug.WriteLine($"Phase detail ID: {pd.Id}, Type: {pd.ProcessPhaseType?.Name ?? "unknown"}");
                }
            }

            var dto = new AmbitionLevelDetailDto
            {
                Id = ambitionLevel.Id,
                Name = ambitionLevel.Name,
                MinScore = ambitionLevel.MinScore,
                MaxScore = ambitionLevel.MaxScore,
                PhaseDetails = ambitionLevel.PhaseDetails?.Select(pd => new ProcessPhaseDetailDto
                {
                    Id = pd.Id,
                    ProcessPhaseTypeName = pd.ProcessPhaseType?.Name,
                    Description = pd.Description,
                    EstimatedBudget = pd.EstimatedBudget,
                    PlatformFeatureLinks = pd.PlatformFeatureLinks
                }).ToList() ?? new List<ProcessPhaseDetailDto>()
            };
            return View(dto);
        }

        private void PopulateProcessPhaseTypesViewBag()
        {
            ViewBag.ProcessPhaseTypes = new SelectList(_ambitionLevelManager.GetAllProcessPhaseTypes()?.ToList() ?? new List<ProcessPhaseType>(), "Id", "Name"); // Changed to manager call
        }

        public IActionResult Create()
        {
            PopulateProcessPhaseTypesViewBag();
            var model = new AmbitionLevelCreateDto
            {
                PhaseDetails = [new ProcessPhaseDetailCreateDto()]
            };
            return View(model);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AmbitionLevelCreateDto dto)
        {
            if (dto.MaxScore < dto.MinScore)
            {
                ModelState.AddModelError("MaxScore", "Maximale score kan niet lager zijn dan minimale score.");
            }
            
            if (dto.MinScore == dto.MaxScore)
            {
                ModelState.AddModelError(string.Empty, "Minimale score mag niet gelijk zijn aan maximale score. De minimale score moet lager zijn dan de maximale score.");
            }

            if (ModelState.IsValid)
            {
                var ambitionLevel = new AmbitionLevel
                {
                    Name = dto.Name,
                    MinScore = dto.MinScore,
                    MaxScore = dto.MaxScore,
                    PhaseDetails = dto.PhaseDetails?.Select(pdDto => new ProcessPhase
                    {
                        ProcessPhaseTypeId = pdDto.ProcessPhaseTypeId,
                        Description = pdDto.Description,
                        EstimatedBudget = pdDto.EstimatedBudget,
                        PlatformFeatureLinks = pdDto.PlatformFeatureLinks ?? "[]"
                    }).ToList() ?? new List<ProcessPhase>()
                };

                _ambitionLevelManager.AddAmbitionLevel(ambitionLevel);
                TempData["SuccessMessage"] = "Ambitieniveau succesvol aangemaakt.";
                return RedirectToAction(nameof(Index));
            }
            PopulateProcessPhaseTypesViewBag();
            return View(dto);
        }
        public IActionResult Edit(int id)
        {
            var ambitionLevel = _ambitionLevelManager.GetAmbitionLevelByIdWithDetails(id);
            if (ambitionLevel == null)
            {
                return NotFound();
            }

            var dto = new AmbitionLevelEditDto
            {
                Id = ambitionLevel.Id,
                Name = ambitionLevel.Name,
                MinScore = ambitionLevel.MinScore,
                MaxScore = ambitionLevel.MaxScore,
                PhaseDetails = ambitionLevel.PhaseDetails?.Select(pd => new ProcessPhaseDetailEditDto
                {
                    Id = pd.Id,
                    ProcessPhaseTypeId = pd.ProcessPhaseTypeId,
                    Description = pd.Description,
                    EstimatedBudget = pd.EstimatedBudget,
                    PlatformFeatureLinks = pd.PlatformFeatureLinks
                }).ToList() ?? new List<ProcessPhaseDetailEditDto>()
            };
            PopulateProcessPhaseTypesViewBag();
            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AmbitionLevelEditDto dto)
        {
            if (id != dto.Id)
            {
                return NotFound();
            }
            if (dto.MaxScore < dto.MinScore)
            {
                ModelState.AddModelError("MaxScore", "Maximale score kan niet lager zijn dan minimale score.");
            }

            if (ModelState.IsValid)
            {
                try
                {                
                    if (dto.PhaseDetails != null)
                    {
                        foreach (var pd in dto.PhaseDetails)
                        {
                            System.Diagnostics.Debug.WriteLine($"DTO Phase detail - ID: {pd.Id}, TypeID: {pd.ProcessPhaseTypeId}");
                        }
                    }
                    
                    var validPhaseDetails = dto.PhaseDetails?
                        .Where(pd => pd.ProcessPhaseTypeId > 0)
                        .ToList() ?? new List<ProcessPhaseDetailEditDto>();
                        
                    System.Diagnostics.Debug.WriteLine($"Edit action: After filtering, {validPhaseDetails.Count} valid phase details remain");
                    
                    // Create a domain model from the DTO
                    var ambitionLevel = new AmbitionLevel
                    {
                        Id = dto.Id,
                        Name = dto.Name,
                        MinScore = dto.MinScore,
                        MaxScore = dto.MaxScore,
                        PhaseDetails = validPhaseDetails
                            .Select(pdDto => new ProcessPhase
                            {
                                Id = pdDto.Id,
                                ProcessPhaseTypeId = pdDto.ProcessPhaseTypeId,
                                Description = pdDto.Description ?? "",
                                EstimatedBudget = pdDto.EstimatedBudget,
                                PlatformFeatureLinks = pdDto.PlatformFeatureLinks ?? "[]",
                                AmbitionLevelId = dto.Id
                            })
                            .ToList()
                    };
                    
                    _ambitionLevelManager.UpdateAmbitionLevel(ambitionLevel);
                    
                    var verifiedAmbitionLevel = _ambitionLevelManager.GetAmbitionLevelByIdWithDetails(id);
                    System.Diagnostics.Debug.WriteLine($"Edit action: After update, ambition level has {verifiedAmbitionLevel?.PhaseDetails?.Count() ?? 0} phase details");
                    
                    TempData["SuccessMessage"] = "Ambitieniveau succesvol bijgewerkt.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                catch (Exception ex) {
                    ModelState.AddModelError("", $"Opslaan mislukt. Probeer opnieuw. Fout: {ex.Message}");
                }
            }
            PopulateProcessPhaseTypesViewBag();
            return View(dto);
        }
        public IActionResult Delete(int id)
        {
            var ambitionLevel = _ambitionLevelManager.GetAmbitionLevelByIdWithDetails(id);
            if (ambitionLevel == null)
            {
                return NotFound();
            }
            var dto = new AmbitionLevelDetailDto 
            {
                Id = ambitionLevel.Id,
                Name = ambitionLevel.Name,
                MinScore = ambitionLevel.MinScore,
                MaxScore = ambitionLevel.MaxScore,
                PhaseDetailsCount = ambitionLevel.PhaseDetails?.Count() ?? 0
            };
            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                if (!_ambitionLevelManager.AmbitionLevelExists(id)) // Changed to manager call
                {
                    return NotFound();
                }
                _ambitionLevelManager.DeleteAmbitionLevel(id); // Changed to manager call
                TempData["SuccessMessage"] = "Ambitieniveau succesvol verwijderd.";
            }
            catch (Exception ex) 
            {
                TempData["ErrorMessage"] = "Fout bij verwijderen: " + ex.Message; 
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
