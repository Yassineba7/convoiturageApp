using CovoiturageApp.Data;
using CovoiturageApp.Hubs;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Bind to an ephemeral port by default to avoid "address already in use" during development.
builder.WebHost.UseUrls("http://127.0.0.1:0");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddSignalR();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Apply migrations at startup. If migrations fail because the database
// already contains the Identity tables (common when switching between
// EnsureCreated and Migrations), fall back to EnsureCreated so the app
// can still run in development.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        logger.LogInformation("Database migrations applied.");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Automatic migrations failed; attempting EnsureCreated().");
        try
        {
            var db = services.GetRequiredService<AppDbContext>();
            if (db.Database.EnsureCreated())
            {
                logger.LogInformation("Database created with EnsureCreated().");
            }
            else
            {
                logger.LogInformation("Database already exists; EnsureCreated() made no changes.");
            }
        }
        catch (Exception e2)
        {
            logger.LogError(e2, "EnsureCreated() also failed.\nPlease inspect the database state or drop and recreate the database before rerunning migrations.");
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// SignalR hub route
app.MapHub<ChatHub>("/chatHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Offres}/{action=Index}/{id?}");

app.Run();
