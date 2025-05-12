using System.Text;
using System.Collections;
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

    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager, IPostManager postManager,
        ILogger<PanelPageController> logger)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
        _postManager = postManager;
        _logger = logger;
    }
    
    [HttpGet]
    public IActionResult Index(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPosts(panel.PanelPage.Id);

        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(panel.PanelPage.Id);
        return View(panelPage);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddPanelPage(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        return View(new NewPanelPageViewModel
            { PanelId = panelId, PanelName = panel.Name, PanelDescription = panel.Description });
        return View(new NewPanelPageViewModel { PanelId = panelId, PanelName = panel.Name, PanelDescription = panel.Description});
    }
    
    [HttpGet]
    public IActionResult PanelPage(long id)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(id);
        return View(panelPage);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public IActionResult AddPanelPage(NewPanelPageViewModel panelPage)
    {
        if (!ModelState.IsValid)
        {
            var panel = _panelManager.GetPanelWithPanelPage(panelPage.PanelId);
            if (panel != null)
            {
                panelPage.PanelName = panel.Name;
                panelPage.PanelDescription = panel.Description;
            }
            return View(panelPage);
        }
        
        var createdPanelPage =
            _meetingManager.AddPanelPage(panelPage.PanelId, panelPage.Status, new List<Recommendation>());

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
        return RedirectToAction("Index", new { panelId = panelPage.PanelId });
    }


    [Authorize(Roles = "organization,admin")] 
    [HttpGet] 
    public IActionResult AddPost(long panelPageId)
    {
        ViewBag.PanelPageId = panelPageId;
        return View(new NewPostViewModel { PanelPageId = panelPageId });
    }

    [HttpPost]
    [Authorize(Roles = "organization")]
    public IActionResult AddPost(NewPostViewModel postModel)
    {
        if (!ModelState.IsValid)
            return View(postModel);

        var post = new Post
        {
            Title = postModel.Title,
            Content = postModel.Content,
            IsPublic = postModel.IsPublic,
            CreatedAt = DateTime.UtcNow,
            PanelPageId = postModel.PanelPageId
        };

        _postManager.AddPost(post);

        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPosts(postModel.PanelPageId);
        if (panelPage == null || panelPage.Panel == null)
        {
            return NotFound("Panel of PanelPage niet gevonden.");
        }

        return RedirectToAction("Index", new { panelId = panelPage.Panel.Id });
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

        return RedirectToAction("Index", new { panelId = post.PanelPage.Panel.Id });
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

    [HttpPost]
    public async Task<IActionResult> Upload(List<IFormFile> files, long panelId)
    {
        var combinedContent = new StringBuilder();
        var i = 0;
        foreach (var file in files)
        {
            if (file.Length > 0)
            {
                i++;
                using var reader = new StreamReader(file.OpenReadStream());
                string content = await reader.ReadToEndAsync();
                combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                combinedContent.AppendLine(content + "\n\n");
            }
        }

        var summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString());
        var panel = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetings(panelId);
        _meetingManager.UpdateMeetingSummary(panel.Panel.Meetings.First().Id,summary);
        Console.WriteLine(combinedContent.ToString());

        return RedirectToAction("Index", new {panelId});
    }
}