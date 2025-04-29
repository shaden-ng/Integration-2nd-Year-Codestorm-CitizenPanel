using System.Text.Json.Serialization;
using DotNetEnv;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL;
using PanelApp.BL.Domain.user;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.lotteryManager;
using PanelApp.BL.meetingManager;
using PanelApp.BL.panelManager;
using PanelApp.BL.postManager;
using PanelApp.BL.userManager;
using PanelApp.DAL.EF;
using PanelApp.DAL.lotteryRepository;
using PanelApp.DAL.meetingRepository;
using PanelApp.DAL.panelRepository;
using PanelApp.DAL.postRepository;
using PanelApp.DAL.selectionRepository;
using PanelApp.DAL.userRepository;
using PanelApp.UI.Web;
using PanelApp.UI.Web.Identities;
using PanelApp.UI.web.Middleware;
using Resend;

// Load environment variables
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Database connection
var connectionString = builder.Configuration.GetConnectionString("PanelAppDbContextConnection") 
    ?? throw new InvalidOperationException("Connection string 'PanelAppDbContextConnection' not found.");

// builder.Services.AddDbContext<PanelAppDbContext>(options =>
//     options.UseNpgsql(connectionString));

builder.Services.AddDbContext<PanelAppDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=PanelAppDb.db");
});    

builder.Services
    .AddTenantContext()
    .AddScoped<TenantMiddleware>();

builder.Services
    .AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PanelAppDbContext>()
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager<MultiTenantSigninManager>()
    ;
// builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

// Dependency Injection
builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(options =>
{
    options.ApiToken = "re_iUb441fW_37JQAMwiT3AB4BoKQQj7KptR";
});
builder.Services.AddTransient<IResend, ResendClient>();

builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IInvitationManager, InvitationManager>();
builder.Services.AddScoped<ILotteryRepository, LotteryRepository>();
builder.Services.AddScoped<ILotteryManager, LotteryManager>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserManager, UserManager>();
builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
builder.Services.AddScoped<IMeetingManager, MeetingManager>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IPostManager, PostManager>();
builder.Services.AddTransient<IEmailManager, EmailManager>();

builder.Services.AddControllersWithViews()
    .AddXmlDataContractSerializerFormatters()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// // Identity setup
// builder.Services.AddDefaultIdentity<IdentityUser>()
//     .AddRoles<IdentityRole>()
//     .AddEntityFrameworkStores<PanelAppDbContext>();


// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrator", policy => policy.RequireRole("Admin"));
    options.AddPolicy("TenantPolicy", policy =>
    {
        policy.RequireClaim("TenantId");
    });
});

// Authorization for WebAPI responses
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

// Database Seeding
// In Program.cs, modify the seeding section:
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PanelAppDbContext>();
    dbContext.Database.EnsureDeleted();
    bool isDbCreated = dbContext.Database.EnsureCreated();
    
    if (isDbCreated)
    {
        // Set a default tenant for seeding
        var tenantContext = scope.ServiceProvider.GetRequiredService<TenantContext>();
        tenantContext.Tenant = new Tenant { Id = "system" }; // or whatever default you want
        
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var identitySeeder = new IdentitySeeder(userManager, roleManager);
        await identitySeeder.SeedAsync();

        DataSeeder.Seed(dbContext);
    }
}

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// using (var scope = app.Services.CreateScope())
// {
//     await scope.ServiceProvider.GetRequiredService<PanelAppDbContext>().Database.MigrateAsync();
// }


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<TenantMiddleware>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
