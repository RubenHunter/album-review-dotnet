using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.EntityFrameworkCore;
using ReviewManagement.BL;
using ReviewManagement.DAL;
using ReviewManagement.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IManager, Manager>();
builder.Services.AddLiveMonitoring();
builder.Services.AddDbContext<ReviewManagementDbContext>(options =>
{
    options.UseSqlite("Data Source=../ReviewManagement.db");
});
builder.Services.AddScoped<IRepository, Repository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetRequiredService<ReviewManagementDbContext>();
    // Only create and seed if the database does not exist
    if (appDbContext.Database.EnsureCreated())
    {
        /*
        // Identity
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        IdentitySeeder identitySeeder = new IdentitySeeder(userManager,roleManager);
        await identitySeeder.SeedAsync();
         */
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

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();