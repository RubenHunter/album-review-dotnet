using Microsoft.EntityFrameworkCore;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.DAL;
using ReviewManagement.DAL.EF;
using ReviewManagement.UI.CA;



DbContextOptionsBuilder dbOptionsBuilder = new DbContextOptionsBuilder<ReviewManagementDbContext>();
dbOptionsBuilder.UseSqlite("Data Source=../../../../ReviewManagement.db");
ReviewManagementDbContext reviewManagementDbContext = new ReviewManagementDbContext(dbOptionsBuilder.Options);
IRepository repository = new Repository(reviewManagementDbContext);
IManager manager = new Manager(repository);
ConsoleUi consoleUi = new ConsoleUi(manager);

reviewManagementDbContext.Database.EnsureDeleted();
bool dBCreated = reviewManagementDbContext.Database.EnsureCreated();
if (dBCreated)
{
    DataSeeder.Seed(reviewManagementDbContext);
}

Console.WriteLine("Welcome to the Album Review Management System!");
consoleUi.Run();
Console.WriteLine("Thank you for using the system. Goodbye!");
