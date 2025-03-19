using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.panelManager;
using PanelApp.BL.selectionManager;
using PanelApp.BL.userManager;
using PanelApp.DAL;
using PanelApp.DAL.EF;
using PanelApp.DAL.selectionRepository;
using PanelApp.DAL.userRepository;
using PanelApp.UI.Web;

var builder = WebApplication.CreateBuilder(args);
//var connectionString = builder.Configuration.GetConnectionString("PanelAppDbContextConnection") ?? throw new InvalidOperationException("Connection string 'PanelAppDbContextConnection' not found.");


// Haal de connection string op uit de environment variable
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");

builder.Services.AddDbContext<PanelAppDbContext>(options =>
{
    if (!string.IsNullOrEmpty(connectionString))
    {
        // Gebruik PostgreSQL als DATABASE_URL is ingesteld
        options.UseNpgsql(connectionString);
        Console.WriteLine(" Verbinding met PostgreSQL...");
    }
    else
    {
        // Gebruik SQLite als DATABASE_URL niet bestaat
        string sqliteConnection = "Data Source=PanelApp.sqlite";
        options.UseSqlite(sqliteConnection);
        Console.WriteLine(" Verbinding met SQLite...");
    }
});

/*
// Add services to the container.
builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=PanelApp.sqlite");
});
*/
// builder.Services.AddScoped<UnitOfWork>();

builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IInvitationManager, InvitationManager>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserManager, UserManager>();
builder.Services.AddControllersWithViews()
    .AddXmlDataContractSerializerFormatters()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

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

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var panelAppDbContext = scope.ServiceProvider.GetService<PanelAppDbContext>();
        panelAppDbContext.Database.EnsureDeleted();
    bool isDbCreated = panelAppDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
        // identity seeding
        var userManager = scope.ServiceProvider.GetService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
        IdentitySeeder identitySeeder = new IdentitySeeder(userManager, roleManager);
        await identitySeeder.SeedAsync();
        // seeding
        DataSeeder.Seed(panelAppDbContext);
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();