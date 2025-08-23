using System.Text.Json.Serialization;
using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReviewManagement.BL;
using ReviewManagement.DAL;
using ReviewManagement.DAL.EF;
using ReviewManagement.UI.MVC;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IManager, Manager>();
builder.Services.AddLiveMonitoring();
builder.Services.AddDbContext<ReviewManagementDbContext>(options =>
{
    options.UseSqlite("Data Source=../ReviewManagement.db");
});

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ReviewManagementDbContext>();

builder.Services.AddScoped<IRepository, Repository>();

builder.Services.AddControllersWithViews().AddXmlDataContractSerializerFormatters()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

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
    var appDbContext = scope.ServiceProvider.GetRequiredService<ReviewManagementDbContext>();
    // Only create and seed if the database does not exist
    if (appDbContext.CreateDatabase(true))
    {
        
        // Identity
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await SeedIdentity(userManager, roleManager);
        DataSeeder.Seed(appDbContext);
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
app.UseAndMapLiveMonitoring();

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();


// C#
async Task SeedIdentity(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
{
    // Ensure roles exist
    if (!await roleManager.RoleExistsAsync(CustomIdentityConstants.AdminRoleName))
        await roleManager.CreateAsync(new IdentityRole(CustomIdentityConstants.AdminRoleName));
    if (!await roleManager.RoleExistsAsync(CustomIdentityConstants.UserRoleName))
        await roleManager.CreateAsync(new IdentityRole(CustomIdentityConstants.UserRoleName));

    // Helper to create user if not exists
    async Task<IdentityUser> EnsureUser(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser(email) { Email = email };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new Exception($"Failed to create user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
        return user;
    }

    var admin = await EnsureUser("x@kdg.be", "Xadmin1!");
    var user1 = await EnsureUser("user1@kdg.be", "Password1!");
    var user2 = await EnsureUser("user2@kdg.be", "Password1!");
    var user3 = await EnsureUser("user3@kdg.be", "Password1!");
    var user4 = await EnsureUser("user4@kdg.be", "Password1!");
    var user5 = await EnsureUser("user5@kdg.be", "Password1!");

    // Assign roles if not already assigned
    if (!await userManager.IsInRoleAsync(admin, CustomIdentityConstants.AdminRoleName))
        await userManager.AddToRoleAsync(admin, CustomIdentityConstants.AdminRoleName);

    foreach (var user in new[] { user1, user2, user3, user4, user5 })
    {
        if (!await userManager.IsInRoleAsync(user, CustomIdentityConstants.UserRoleName))
            await userManager.AddToRoleAsync(user, CustomIdentityConstants.UserRoleName);
    }
}

public partial class Program {}