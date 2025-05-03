using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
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
            return View();
        }

        string stringFileName = UploadFile(panel.Logo);
        
        // TODO replace username var with this when identity user implemented "userName = _userManager.GetUserName(User);"
        var user = await _userManager.GetUserAsync(User);
        var userEmail = await _userManager.GetEmailAsync(user);

        var org = _manager.GetOrgByUsername(userEmail);
        var addedPanelCriteria = _criteriaManager.AddPanelCriteria(panel.Criterias, true); //TODO default waarde veranderen adhv hoe de gebruiker het wilt (crossed of niet)
        
        var addedPanel = _manager.AddPanel(panel.Name, panel.Description, panel.Size, "/uploads/" + stringFileName, org, addedPanelCriteria);
        //redirect to details page of the added panel
        return RedirectToAction("Details", "MyPanel", new { id = addedPanel.Id });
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