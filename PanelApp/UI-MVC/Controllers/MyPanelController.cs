using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

[Authorize(Roles = "organization")]
public class MyPanelController : Controller
{
    private readonly IPanelManager _manager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ICriteriaManager _criteriaManager;
    private readonly GeoDataService _geoDataService;

    public MyPanelController(IPanelManager manager, UserManager<IdentityUser> userManager,
        IWebHostEnvironment webHostEnvironment, ICriteriaManager criteriaManager,GeoDataService geoDataService)
    {
        _manager = manager;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
        _criteriaManager = criteriaManager;
        _geoDataService = geoDataService;
    }

    [HttpGet]
    public async Task<IActionResult> Add()
    {
        var dropDownItems = await _geoDataService.GetMunicipalities();
        ViewBag.DropdownOptions = dropDownItems;
        return View();
    }

    [HttpGet] //todo VERWIJDEREN
    public IActionResult Details(long panelId)
    {
        var panel = _manager.GetPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(panelId);
        return View(panel);
    }

    [HttpPost]
    public async Task<IActionResult> Add(NewPanelViewModel panel)
    {
        if (!ModelState
                .IsValid) //check if the object is not valid using the validation set by validation keywords and costun
        {
            var dropDownItems = await _geoDataService.GetMunicipalities();
            ViewBag.DropdownOptions = dropDownItems;
            return View();
        }

        string stringFileName = UploadFile(panel.Logo);
        
        var user = await _userManager.GetUserAsync(User);
        var userEmail = await _userManager.GetEmailAsync(user);

        var org = _manager.GetOrgByUsername(userEmail);


        var criterias = new List<Criteria>();
        foreach (var c in panel.Criterias)
        {
            criterias.Add(new Criteria
            {
                AskCandidate = c.AskCandidate,
                CriteriaDescription = c.CriteriaDescription.ToUpper(),
                CitizenCharacteristic = c.CitizenCharacteristic,
                AnswerOptions = c.AnswerOptions
            });
        }

        var addedPanelCriteria = _criteriaManager.AddPanelCriteria(criterias, true);

        var addedPanel = _manager.AddPanel(panel.Name, panel.Description, panel.Size,
            Path.Combine(/*"/uploads",*/ stringFileName), org, addedPanelCriteria);
        return RedirectToAction("AddPanelPage", "PanelPage", new { panelId = addedPanel.Id });
    }

    private string UploadFile(IFormFile file)
    {
        if (file == null)
        {
            // Fallback als geen bestand gekozen
            return "https://storage.googleapis.com/burgerpanel-bucket/CodeStormLogo.png";
        }

        string fileExtension = Path.GetExtension(file.FileName);
        string fileName = $"{Guid.NewGuid()}{fileExtension}";

        // ➕ Je kan ook lokaal opslaan als back-up of voor debug
        // string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
        // if (!Directory.Exists(uploadDir))
        //     Directory.CreateDirectory(uploadDir);
        //
        // string filePath = Path.Combine(uploadDir, fileName);
        // using (var fileStream = new FileStream(filePath, FileMode.Create))
        // {
        //     file.CopyTo(fileStream);
        // }

        // 🔁 Stuur een publieke GCS-link terug (de app verwacht een URL)
        return $"https://storage.googleapis.com/burgerpanel-bucket/{fileName}";
    }

}