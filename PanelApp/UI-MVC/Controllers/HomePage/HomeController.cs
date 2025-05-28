using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.EmailManager;
using PanelApp.BL.HomePageManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.ViewModel.HomePage;
using PanelApp.UI.Web.Models.ViewModel.Selection;

namespace PanelApp.UI.Web.Controllers.HomePage;

public class HomeController : Controller
{
    // private readonly IHttpClientFactory _httpClientFactory;
    // private readonly string _newsApiKey = "4SNVCgPTHEO6AJW05MSpbFyXqhbRgHs4oFA31ONF";
    
    private readonly IHomePageManager _homePageManager;
    private readonly ILogger<HomeController> _logger;
    private readonly IEmailManager _emailManager;
    
    public HomeController(IHomePageManager homePageManager, ILogger<HomeController> logger, IEmailManager emailManager 
        // ,IHttpClientFactory httpClientFactory
        )
    {
        _homePageManager = homePageManager;
        _logger = logger;
        _emailManager = emailManager;
        // _httpClientFactory = httpClientFactory;
    }

    public IActionResult Index()
    {
        var content = _homePageManager.GetAllContents();
        return View(content);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Faq()
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    [HttpGet]
    public IActionResult Contact(long id)
    {
        _homePageManager.GetContactInfo(id);
        return View();
    }
    
    [HttpPost]
    public IActionResult Contact(ContactViewModel contactVm)
    {
        if (ModelState.IsValid)
        {
            var contact = new Contact
            {
                Name = contactVm.Name,
                Email = contactVm.Email,
                Message = contactVm.Message,
                Subject = contactVm.Subject
            };

            _homePageManager.AddContact(contact);
        
            TempData["SuccessMessage"] = "Uw bericht is succesvol verzonden!";
            return RedirectToAction("Contact"); 
        }

        return View(contactVm); 
    }
    
    // public async Task<IActionResult> Index()
    // {
    //     var contentSections = _homePageManager.GetAllContents();
    //     var httpClient = _httpClientFactory.CreateClient();
    //
    //     var response = await httpClient.GetAsync($"https://api.thenewsapi.com/v1/news/top?locale=be&api_token={_newsApiKey}");
    //
    //     var newsArticles = new List<NewsArticle>();
    //
    //     if (response.IsSuccessStatusCode)
    //     {
    //         var json = await response.Content.ReadAsStringAsync();
    //         using var doc = JsonDocument.Parse(json);
    //
    //         if (doc.RootElement.TryGetProperty("data", out var articles))
    //         {
    //             foreach (var article in articles.EnumerateArray().Take(5))
    //             {
    //                 newsArticles.Add(new NewsArticle
    //                 {
    //                     Title = article.GetProperty("title").GetString(),
    //                     Description = article.GetProperty("description").GetString(),
    //                     Url = article.GetProperty("url").GetString(),
    //                     Source = article.GetProperty("source").GetString(),
    //                     PublishedAt = article.GetProperty("published_at").GetString()
    //                 });
    //             }
    //         }
    //     }
    //
    //     var viewModel = new HomePageViewModel
    //     {
    //         ContentSections = contentSections,
    //         NewsArticles = newsArticles
    //     };
    //
    //     return View(viewModel);
    // }
}
