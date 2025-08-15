using Microsoft.AspNetCore.Mvc;

namespace ReviewManagement.UI.MVC.Controllers;

public class PublisherController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}