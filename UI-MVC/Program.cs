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
    if (appDbContext.Database.EnsureCreated())
    {
        
        // Identity
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        SeedIdentity(userManager, roleManager);
         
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


void SeedIdentity(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
{
    var adminRole = new IdentityRole
    {
        Name = CustomIdentityConstants.AdminRoleName
    };
    roleManager.CreateAsync(adminRole).Wait();
    var userRole = new IdentityRole
    {
        Name = CustomIdentityConstants.UserRoleName
    };
    roleManager.CreateAsync(userRole).Wait();
    
    var admin = new IdentityUser("x@kdg.be")
    {
        Email = "x@kdg.be"
    };
    userManager.CreateAsync(admin, "x!");
        
    var user1 = new IdentityUser("user1@kdg.be")
    {
        Email = "user1@kdg.be"
    };
    userManager.CreateAsync(user1, "Password1!");
        
        
    var user2 = new IdentityUser("user2@kdg.be")
    {
        Email = "user2@kdg.be"
    };
    userManager.CreateAsync(user2, "Password1!");
        
    var user3 = new IdentityUser("user3@kdg.be")
    {
        Email = "user3@kdg.be"
    };
    userManager.CreateAsync(user3, "Password1!");
        
    var user4 = new IdentityUser("user4@kdg.be")
    {
        Email = "user4@kdg.be"
    };
    userManager.CreateAsync(user4, "Password1!");
        
    var user5 = new IdentityUser("user5@kdg.be")
    {
        Email = "user5@kdg.be"
    };
    userManager.CreateAsync(user5, "Password1!");
        
    userManager.AddToRoleAsync(admin, CustomIdentityConstants.AdminRoleName);
    userManager.AddToRoleAsync(user1, CustomIdentityConstants.UserRoleName);
    userManager.AddToRoleAsync(user2, CustomIdentityConstants.UserRoleName);
    userManager.AddToRoleAsync(user3, CustomIdentityConstants.UserRoleName);
    userManager.AddToRoleAsync(user4, CustomIdentityConstants.UserRoleName);
    userManager.AddToRoleAsync(user5, CustomIdentityConstants.UserRoleName);
    
}