using Microsoft.AspNetCore.Mvc;
using ReviewManagement.BL;

namespace ReviewManagement.UI.MVC.Controllers;

public class CriticController : Controller
{
    private readonly IManager _manager;
    
    public CriticController(IManager manager)
    {
        _manager = manager;
    }

    public IActionResult Details(int id)
    {
        var critic = _manager.GetCritic(id);
        if (critic == null)
        {
            return NotFound();
        }

        return View(critic);
    }
    
}