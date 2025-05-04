using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.meetingManager;
using PanelApp.BL.panelManager;
using PanelApp.BL.postManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class PanelPageController : Controller
{
    private readonly IMeetingManager _meetingManager;
    private readonly IPanelManager _panelManager;
    private readonly IPostManager _postManager;
    private ILogger<PanelPageController> _logger;

    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager, IPostManager postManager, ILogger<PanelPageController> logger)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
        _postManager = postManager;
        _logger = logger;
    }
    
    [HttpGet]
    public IActionResult Index(long panelId)
    {
        ViewBag.PanelId = panelId;
        var panel = _panelManager.GetPanelsWithRecommendations(panelId);
        if (panel == null)
        {
            return NotFound();
        }

        var panelPage = panel.PanelPage;
        if (panelPage == null)
        {
            return NotFound();
        }
        
        // Ensure Posts are loaded
        panelPage.Posts = _postManager.GetPostsByPanelPageId(panelPage.Id).ToList();
        
        return View(panelPage);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddPanelPageWithRecommendation(long panelId)
    {
        ViewBag.PanelId = panelId;
        return View(new NewPanelPageViewModel { PanelId = panelId });
    }
    
    [HttpGet]
    public IActionResult PanelPage(long id)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationById(id);
        return View(panelPage);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public IActionResult AddPanelPageWithRecommendation(NewPanelPageViewModel panelPage)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PanelId = panelPage.PanelId;
            return View(panelPage);
        }
        
        var createdPanelPage = _meetingManager.AddPanelPage(panelPage.Title, panelPage.Description, panelPage.Status, panelPage.PanelId, new List<Recommendation>());
        
        try
        {
            if (panelPage.Recommendations != null)
            {
                foreach (var rec in panelPage.Recommendations)
                {

                    var period = new Period
                    {
                        StartDate = rec.Period.StartDate,
                        EndDate = rec.Period.EndDate
                    };

                    _logger.LogInformation($"Adding recommendation: {rec.Title}");
                    var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN,
                        new List<VoteOption>(), createdPanelPage, rec.SelectedVoteOptionType, period);
                    _meetingManager.AddVoteOption(recommendation.Id);
                }
            } 
        }         
        catch (ValidationException ex)
        {
            var errorMessages = ex.Message.Split('|');
            foreach (var errorMessage in errorMessages)
            {
                ModelState.AddModelError("", errorMessage);
                return View(panelPage);
            }
        }
        return RedirectToAction("PanelPage", new { id = createdPanelPage.Id });
    }
    
    [Authorize(Roles = "organization,admin")]
    [HttpGet]
    public IActionResult AddPost(long panelPageId)
    {
        ViewBag.PanelPageId = panelPageId;
        return View(new NewPostViewModel { PanelPageId = panelPageId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddPost(NewPostViewModel postModel)
    {
        if (!ModelState.IsValid) return View(postModel);

        var post = new Post
        {
            Title = postModel.Title,
            Content = postModel.Content,
            IsPublic = postModel.IsPublic,
            CreatedAt = DateTime.UtcNow,
            PanelPageId = postModel.PanelPageId
        };

        _postManager.AddPost(post);
        
        // Go back to panelPage op basis van panelPageId
        var panelPage = _meetingManager.GetPanelPagelById(postModel.PanelPageId);
        if (panelPage == null)
        {
            return NotFound();
        }
    
        return RedirectToAction("Index", new { panelId = panelPage.PanelId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult EditPost(long postId)
    {
        var post = _postManager.GetPostById(postId);
        if (post == null)
        {
            return NotFound();
        }

        var editPostModel = new EditPostViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            IsPublic = post.IsPublic,
            PanelPageId = post.PanelPageId
        };

        return View(editPostModel);
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult EditPost(EditPostViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var post = _postManager.GetPostById(model.Id);
        if (post == null)
        {
            return NotFound();
        }

        post.Title = model.Title;
        post.Content = model.Content;
        post.IsPublic = model.IsPublic;

        _postManager.UpdatePost(post);

        return RedirectToAction("Index", new { panelId = post.PanelPageId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult DeletePost(long postId, long panelPageId)
    {
        var post = _postManager.GetPostById(postId);
        if (post == null)
        {
            return NotFound();
        }

        _postManager.RemovePost(post);

        return RedirectToAction("Index", new { panelId = panelPageId });
    }
}