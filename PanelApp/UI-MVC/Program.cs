using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL;
using PanelApp.DAL;
using PanelApp.DAL.EF;
using PanelApp.UI.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=PanelApp.sqlite");
});

// builder.Services.AddScoped<UnitOfWork>();

builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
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
    var streamerDbContext = scope.ServiceProvider.GetService<PanelAppDbContext>();
        streamerDbContext.Database.EnsureDeleted();
    bool isDbCreated = streamerDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
        // identity seeding
        var userManager = scope.ServiceProvider.GetService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
        IdentitySeeder identitySeeder = new IdentitySeeder(userManager, roleManager);
        await identitySeeder.SeedAsync();
        // seeding
        SeedIdentity(userManager,roleManager);
        DataSeeder.Seed(streamerDbContext);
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

void SeedIdentity(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) //this should make IdentitySeeder.cs redundant
{
    var admin = new IdentityUser
    {
        UserName = "admin@kdg.be",
        Email = "admin@kdg.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(admin, "Adm1n!").Wait();
    //Use CustomIdentityConstants.cs to avoid typos. Work smart!!
    var adminRole = new IdentityRole
    {
        Name = CustomIdentityConstants.AdminRoleName
    };
    roleManager.CreateAsync(adminRole).Wait();
    var orgRole = new IdentityRole
    {
        Name = CustomIdentityConstants.OrganizationRoleName
    };
    roleManager.CreateAsync(orgRole).Wait();
    userManager.AddToRoleAsync(admin, CustomIdentityConstants.AdminRoleName).Wait();
}