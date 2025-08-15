using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.UI.MVC.Models.Dto;

namespace ReviewManagement.UI.MVC.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous] 
public class PublishersController : Controller
{
    private readonly IManager _manager;
    
    public PublishersController(IManager manager)
    {
        _manager = manager;
    }

    [HttpGet]
    public IActionResult Index()
    {
        IEnumerable<Publisher> publishers = _manager.GetAllPublishers();
        if (!publishers.Any())
        {
            return NoContent();
        }
        return Ok(publishers);
    }

    [HttpGet("{id}")]
    public IActionResult GetPublisher(int id)
    {
        Publisher publisher = _manager.GetPublisher(id);
        if (publisher == null)
        {
            return NotFound();
        }
        return Ok(publisher);
    }

    [HttpPost]
    public IActionResult Post(NewPublisherDto publisher)
    {
        Publisher createpublisher = _manager.AddPublisher(publisher.Name, publisher.MarketValue, publisher.CEOName, publisher.YearFounded, publisher.RegisteredAddress, publisher.NumberOfEmployees, publisher.Country);
        return CreatedAtAction("GetPublisher", new { id = createpublisher.Id }, createpublisher);
    }
    
    
}