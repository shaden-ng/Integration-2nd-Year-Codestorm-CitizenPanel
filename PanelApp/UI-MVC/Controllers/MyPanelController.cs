using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;
    
[Authorize (Roles = "organization")]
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

    [HttpGet]
    public IActionResult Details(int id)
    {
        var panel = _manager.GetPanelWithPanelCriteria(id);
        return View(panel);
    }
    
    [HttpPost]
    public async Task<IActionResult> Add(NewPanelViewModel panel)
    {
        if (!ModelState
                .IsValid) //check if the object is not valid using the validation set by validation keywords and costum
        {
            var dropDownItems = await _geoDataService.GetMunicipalities();
            ViewBag.DropdownOptions = dropDownItems;
            return View();
        }

        string stringFileName = UploadFile(panel.Logo);
        
        var user = await _userManager.GetUserAsync(User);
        var userEmail = await _userManager.GetEmailAsync(user);

        var org = _manager.GetOrgByUsername(userEmail);
        var addedPanelCriteria = _criteriaManager.AddPanelCriteria(panel.Criterias, true); //TODO default waarde veranderen adhv hoe de gebruiker het wilt (crossed of niet)
        
        var addedPanel = _manager.AddPanel(panel.Name, panel.Description, panel.Size, Path.Combine("/uploads", stringFileName), org, addedPanelCriteria);
        return RedirectToAction("AddPanelPage", "PanelPage", new {panelId = addedPanel.Id});
    }

    private string UploadFile(IFormFile file)
    { //    "CodeStormLogo.png"
        string fileName = "https://storage.googleapis.com/burgerpanel-bucket/CodeStormLogo.png";
        if (file != null)
        {
            string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            
            // Ensure the uploads directory exists
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }
            
            string fileExtension = Path.GetExtension(file.FileName);
            fileName = Guid.NewGuid().ToString() + fileExtension; // Generate unique file name

            string filePath = Path.Combine(uploadDir, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }
            
        }
        //return Path.Combine("/uploads", fileName);

        return fileName;
    }
}