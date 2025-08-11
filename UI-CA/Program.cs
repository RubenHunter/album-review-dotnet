using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.DAL;
using ReviewManagement.UI.CA;



Console.WriteLine("Welcome to the Album Review Management System!");

// Initialize Repository and Manager
IRepository repository = new InMemoryRepository();
IManager manager = new Manager(repository);

// Initialize Console UI with Manager
ConsoleUi ui = new ConsoleUi(manager);
ui.Run();

Console.WriteLine("Thank you for using the system. Goodbye!");
