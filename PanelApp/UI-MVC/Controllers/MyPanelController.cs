using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.CloudStorageManager;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.LotteryManager;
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
    private readonly ICloudStorageService _cloudStorageService;
    private readonly ILotteryManager _lotteryManager;


    public MyPanelController(IPanelManager manager, UserManager<IdentityUser> userManager,
        IWebHostEnvironment webHostEnvironment, ICriteriaManager criteriaManager,GeoDataService geoDataService,ICloudStorageService cloudStorageService, ILotteryManager lotteryManager)
    {
        _manager = manager;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
        _criteriaManager = criteriaManager;
        _geoDataService = geoDataService;
        _cloudStorageService = cloudStorageService;
        _lotteryManager = lotteryManager;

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

        string stringFileName = await UploadFileAsync(panel.Logo);
        
        var user = await _userManager.GetUserAsync(User);
        var userEmail = await _userManager.GetEmailAsync(user);

        var org = _manager.GetOrgByUsername(userEmail);


        var criterias = new List<Criteria>();
        foreach (var c in panel.Criterias)
        {
            foreach (var ao in c.AnswerOptions)
            {
                Criteria criteria = new Criteria
                {
                    AskCandidate = c.AskCandidate,
                    CriteriaDescription = ao.Description,
                    Percentage = ao.Weight,
                    Crossed = c.Crossed
                };
                _criteriaManager.AddCharacteristicToCriteria(criteria, c.CriteriaDescription,ao.Description);
                criterias.Add(criteria);
            }
        }
        //Cross
        criterias = _criteriaManager.CrossCriteriaCharacteristics(criterias).ToList();
        
        //Add
        var addedPanelCriteria = _criteriaManager.AddPanelCriteria(criterias);

        var addedPanel = _manager.AddPanel(panel.Name, panel.Description, panel.Size,
            Path.Combine(/*"/uploads",*/ stringFileName), org, addedPanelCriteria);
        return RedirectToAction("AddPanelPage", "PanelPage", new { panelId = addedPanel.Id });
    }

    private async Task<string> UploadFileAsync(IFormFile file)
    {
        if (file == null)
        {
            return "https://storage.googleapis.com/burgerpanel-bucket/CodeStormLogo.png";
        }

        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

        string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        if (isDevelopment)
        {
            // Lokale opslag
            string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            string filePath = Path.Combine(uploadDir, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return lokale URL (voor weergave in browser)
            return $"/uploads/{fileName}";
        }
        else
        {
            // Upload naar Google Cloud Storage
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            string contentType = file.ContentType;

            string key = await _cloudStorageService.UploadFileAsync(memoryStream, fileName, contentType);
            return _cloudStorageService.GetFileUrl(key);
        }
    }



}