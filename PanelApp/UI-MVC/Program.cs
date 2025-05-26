using System.Text.Json.Serialization;
using DotNetEnv;
using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.LotteryManager;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.PanelManager;
using PanelApp.BL.PostManager;
using PanelApp.BL.UserManager;
using PanelApp.DAL.CriteriaRepository;
using PanelApp.DAL.EF;
using PanelApp.DAL.HomePageRepository;
using PanelApp.DAL.LotteryRepository;
using PanelApp.DAL.MeetingRepository;
using PanelApp.DAL.PanelRepository;
using PanelApp.DAL.PostRepository;
using PanelApp.DAL.SelectionRepository;
using PanelApp.DAL.UserRepository;
using PanelApp.UI.Web;
using Resend;
using PanelApp.BL.QuizManager;
using PanelApp.DAL.QuizRepository;
using Microsoft.Extensions.FileProviders;
using PanelApp.BL.EmailManager;
using PanelApp.BL.HomePageManager;
using PanelApp.BL.LotteryManager;
using PanelApp.DAL.ProcessPhaseTypeRepository;
using PanelApp.DAL.AmbitionLevelRepository;
using PanelApp.BL.AmbitionLevelManager;
using PanelApp.BL.CloudStorageManager;
using PanelApp.BL.ExplorationManager;
using PanelApp.BL.ProcessPhaseTypeManager;
using PanelApp.DAL.ExplorationRepository;
using PanelApp.BL.SurveyManager;
using PanelApp.DAL.SurveyRepository;

Env.Load();
/*
var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

var builder = WebApplication.CreateBuilder(args);

var connectionStringg = builder.Configuration.GetConnectionString("PanelAppDbContextConnection") ?? throw new InvalidOperationException("Connection string 'PanelAppDbContextConnection' not found.");

if (env == "Development" && !string.IsNullOrEmpty(connectionStringg))
{
builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=PanelAppDb.db");
});
}else
{
    var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
                           ?? throw new InvalidOperationException("Environment variable 'DATABASE_URL' not found.");
    if (!string.IsNullOrEmpty(connectionString))
    {
// // // // // // // //  //  //Configureer de database met PostgreSQL
        builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
        {
            dbContextOptionsBuilder.UseNpgsql(connectionString); // Gebruik PostgreSQL in plaats van SQLite
        });
// // // // // // // //  // // //
    }
    var openApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? throw new InvalidOperationException("OpenAI API key not found.");
    
}  
 */

var builder = WebApplication.CreateBuilder(args);

// // // // // // // // Haal de connection string op uit de environment variable
             var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
                                     ?? throw new InvalidOperationException("Environment variable 'DATABASE_URL' not found.");
      if (!string.IsNullOrEmpty(connectionString))
            {
// // // // // // // //  //  //Configureer de database met PostgreSQL
               builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
            {
                     dbContextOptionsBuilder.UseNpgsql(connectionString); // Gebruik PostgreSQL in plaats van SQLite
              });
// // // // // // // //  // // //
            }
   
/*
 if(!string.IsNullOrEmpty(connectionString))
 {
    // Add services to the container.
    builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
    {
        dbContextOptionsBuilder.UseSqlite("Data Source=PanelAppDb.db");
    });    
}
*/
// builder.Services.AddScoped<UnitOfWork>();

builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>( o =>
{
    o.ApiToken = "re_iUb441fW_37JQAMwiT3AB4BoKQQj7KptR";
} );
builder.Services.AddTransient<IResend, ResendClient>();

builder.Services.AddScoped<IHomePageManager, HomePageManager>();
builder.Services.AddScoped<IHomePageRepository, HomePageRepository>();
builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IInvitationManager, InvitationManager>();
builder.Services.AddScoped<ILotteryRepository, LotteryRepository>();
builder.Services.AddScoped<LotterySolverService>();
builder.Services.AddScoped<ILotteryManager, LotteryManager>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserManager, UserManager>();
builder.Services.AddScoped<ICriteriaManager, CriteriaManager>();
builder.Services.AddScoped<ICriteriaRepository, CriteriaRepository>();
builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
builder.Services.AddScoped<IMeetingManager, MeetingManager>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IPostManager, PostManager>();
builder.Services.AddScoped<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<IQuizManager, QuizManager>();
builder.Services.AddTransient<IEmailManager, EmailManager>();
builder.Services.AddScoped<GeoDataService>();
builder.Services.AddTransient<IUserManager, UserManager>();
// builder.Services.AddTransient<IAntwerpApiManager, AntwerpApiManager>();
// builder.Services.AddTransient<CandidateDataSeeder>();
builder.Services.AddScoped<IAmbitionLevelRepository, AmbitionLevelRepository>();
builder.Services.AddScoped<IProcessPhaseTypeRepository, ProcessPhaseTypeRepository>();
builder.Services.AddScoped<IAmbitionLevelManager, AmbitionLevelManager>();
builder.Services.AddScoped<IProcessPhaseTypeManager, ProcessPhaseTypeManager>();
builder.Services.AddScoped<IExplorationRepository, ExplorationRepository>();
builder.Services.AddScoped<IExplorationManager, ExplorationManager>();
builder.Services.AddScoped<ICloudStorageService, CloudStorageService>();


// Register Google Forms and Survey services
builder.Services.AddScoped<IGoogleFormsManager, GoogleFormsManager>();
builder.Services.AddScoped<ISurveyRepository, SurveyRepository>();
builder.Services.AddScoped<ISurveyManager, SurveyManager>();

builder.Services.AddControllersWithViews()
    .AddXmlDataContractSerializerFormatters()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddControllersWithViews()
     .AddSessionStateTempDataProvider(); // Use session for TempData
/*
if (env == "Development")
{

builder.Services.AddSession(); // Enable session
}
else
{
// // // // // // // Redis connection uit environment
// // // // // //
    var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION")
                          ?? throw new InvalidOperationException("REDIS_CONNECTION not set");
// // // // // //
    var redis = ConnectionMultiplexer.Connect(redisConnection);
// // // // // //
// // // // // //
// // // // // // // 🔐 Voeg deze regel toe om sessies consistent te houden op alle VM's
    builder.Services.AddDataProtection()
        .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys")
        .SetApplicationName("BurgerPanelApp");
// // // // // //
// // // // // // // Redis cache gebruiken voor sessie-opslag
    builder.Services.AddStackExchangeRedisCache(options => { options.Configuration = redisConnection; });
// // // // //
// // // // // // Sessies correct configureren met Redis
    builder.Services.AddSession(options =>
    {
        options.Cookie.Name = ".BurgerPanel.Session";
        options.IdleTimeout = TimeSpan.FromHours(1);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });
}
*/

var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION")
                      ?? throw new InvalidOperationException("REDIS_CONNECTION not set");
// // // // // //
var redis = ConnectionMultiplexer.Connect(redisConnection);
// // // // // //
// // // // // //
// // // // // // // 🔐 Voeg deze regel toe om sessies consistent te houden op alle VM's
builder.Services.AddDataProtection()
    .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys")
    .SetApplicationName("BurgerPanelApp");
// // // // // //
// // // // // // // Redis cache gebruiken voor sessie-opslag
builder.Services.AddStackExchangeRedisCache(options => { options.Configuration = redisConnection; });
// // // // //
// // // // // // Sessies correct configureren met Redis
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".BurgerPanel.Session";
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
}); 


// Add the HTTP context accessor
builder.Services.AddHttpContextAccessor();

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PanelAppDbContext>();

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrator", policy => policy.RequireRole("Admin"));
});

// authorization WebAPI: fix responses
builder.Services.ConfigureApplicationCookie(cfg =>
{
    cfg.Events.OnRedirectToLogin += ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = 401;
        }

        return Task.CompletedTask;
    };

    cfg.Events.OnRedirectToAccessDenied += ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = 403;
        }

        return Task.CompletedTask;
    };
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var panelAppDbContext = scope.ServiceProvider.GetService<PanelAppDbContext>();
    //panelAppDbContext.Database.EnsureDeleted();
     //panelAppDbContext.Database.Migrate(); // toepassen van bestaande migraties

   // bool isDbCreated = panelAppDbContext.Database.EnsureCreated(); // Code First-trigger
   // if (isDbCreated)
  //  {
 // if (panelAppDbContext.CreateDatabase(dropDatabase:true))
 
 /*
 if (env == "Development")
 {
     // Alleen lokaal gebruiken — verwijder en hercreëer database
     panelAppDbContext.Database.EnsureDeleted();
     panelAppDbContext.Database.EnsureCreated();
 } else
 */
 {
     // In productie: NIET deleten, maar wel aanmaken als niet bestaat
     panelAppDbContext.Database.EnsureCreated();
 }
  {
        // identity seeding
        var userManager = scope.ServiceProvider.GetService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
        // Seed enkel als er nog geen users of roles zijn
        if (!userManager.Users.Any() && !roleManager.Roles.Any())
        {
            IdentitySeeder identitySeeder = new IdentitySeeder(userManager, roleManager);
            await identitySeeder.SeedAsync();
        }

        if (!panelAppDbContext.HomePageContents.Any()
            && !panelAppDbContext.Panels.Any()
            && !panelAppDbContext.Organizations.Any()
            && !panelAppDbContext.Posts.Any())
        {

            // seeding
            DataSeeder.Seed(panelAppDbContext);
        }

        // Seed candidates data
        var candidateDataSeeder = scope.ServiceProvider.GetService<CandidateDataSeeder>();
        // await candidateDataSeeder.SeedCandidatesAsync();
   }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//if (env != "Development")
{
    var client = StorageClient.Create(); // gebruikt automatisch GOOGLE_APPLICATION_CREDENTIALS
}
 
 

app.UseHttpsRedirection();
app.UseCookiePolicy();

app.UseStaticFiles();

// Serve Vite-built files
app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/dist")),
    RequestPath = "",
    EnableDefaultFiles = true
});

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();