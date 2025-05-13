using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.invitationManager;
using PanelApp.BL.panelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;
    
[Authorize (Roles = "organization")]
public class MyPanelController : Controller
{
    private readonly IPanelManager _manager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ICriteriaManager _criteriaManager;

    public MyPanelController(IPanelManager manager, UserManager<IdentityUser> userManager,
        IWebHostEnvironment webHostEnvironment, ICriteriaManager criteriaManager)
    {
        _manager = manager;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
        _criteriaManager = criteriaManager;

    }

    [HttpGet]
    public IActionResult Add()
    {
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
        if (!ModelState.IsValid) //check if the object is not valid using the validation set by validation keywords and costun
        {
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
                CitizenCharacteristic = c.CitizenCharacteristic,
                AnswerOptions = c.AnswerOptions
            });
        }
        
        //TODO add key value to criteria.characteristic map for each
        var addedPanelCriteria = _criteriaManager.AddPanelCriteria(criterias, true);
        
        var addedPanel = _manager.AddPanel(panel.Name, panel.Description, panel.Size, Path.Combine("/uploads", stringFileName), org, addedPanelCriteria);
        return RedirectToAction("AddPanelPageWithRecommendation", "PanelPage", new {panelId = addedPanel.Id});
    }

    private string UploadFile(IFormFile file)
    {
        string fileName = "CodeStormLogo.png";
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
        return fileName;
    }
}