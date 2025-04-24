using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.panelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class PanelController: Controller
{
    private readonly IPanelManager _panelManager;
    private readonly UserManager<IdentityUser> _userManager;

    public PanelController(IPanelManager panelManager, UserManager<IdentityUser> userManager)
    {
        _panelManager = panelManager;
        _userManager = userManager;
    }
    
    [HttpGet]
    public async Task<IActionResult> OngoingPanels()
    {
        //Fetch the logged-in user
        var loggedInUser = await _userManager.GetUserAsync(User);

        if (loggedInUser != null && User.IsInRole("organization"))
        {
            //Filter panels for the logged-in organization
            var panels = _panelManager.GetPanelsWithPanelPageByOrganization(loggedInUser.Email);
            return View(panels);
        }
        // If not an organization, fetch all panels or handle accordingly
        var allPanels = _panelManager.GetAllPanelsWithPanelPage();
        return View(allPanels);
    }
    
    [Authorize(Roles = "organization,admin")]
    [HttpGet]
    public IActionResult EditPanel(long id)
    {
        var panel = _panelManager.GetPanelById(id);
        if (panel == null)
        {
            return NotFound();
        }

        var model = new EditPanelViewModel
        {
            Id = panel.Id,
            Name = panel.Name,
            Description = panel.Description,
            Size = panel.Size,
            ExistingLogo = panel.Logo
        };

        return View(model);
    }
    
    [Authorize(Roles = "organization,admin")]
    [HttpPost]
    public IActionResult EditPanel(EditPanelViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Fetch the panel to update
        var panel = _panelManager.GetPanelById(model.Id);
        if (panel == null)
        {
            return NotFound(); // Panel not found
        }

        // Handle logo upload and get the updated path
        string logoPath = ProcessLogoUpload(model.Logo, panel.Logo);

        // Update the panel properties
        panel.Name = model.Name;
        panel.Description = model.Description;
        panel.Size = model.Size;
        panel.Logo = logoPath;
        _panelManager.UpdatePanel(panel);

        return RedirectToAction("OngoingPanels");
    }

    [HttpGet]
    public IActionResult AboutPanels()
    {
        return View();
    }
    
    public IActionResult Process()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult TestPanel()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Participate()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult EndedPanels()
    {
        return View();
    }
    
    private string ProcessLogoUpload(IFormFile logoFile, string existingLogoPath)
    {
        if (logoFile == null)
        {
            return existingLogoPath; // Keep the existing logo path if no new file is provided
        }

        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
        if (!Directory.Exists(uploadDir))
        {
            Directory.CreateDirectory(uploadDir);
        }

        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
        string filePath = Path.Combine(uploadDir, fileName);
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            logoFile.CopyTo(fileStream);
        }

        return "/uploads/" + fileName; // Return the new logo path
    }
}


