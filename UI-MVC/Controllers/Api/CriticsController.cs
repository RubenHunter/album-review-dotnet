using Microsoft.AspNetCore.Mvc;
using ReviewManagement.BL;
using ReviewManagement.UI.MVC.Models.Dto;

namespace ReviewManagement.UI.MVC.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class CriticsController : Controller
{
    private readonly IManager _manager;
    
    public CriticsController(IManager manager)
    {
        _manager = manager;
    }
    
    [HttpGet("{criticId:int}/reviews")]
    public IActionResult GetReviewsByCritic(int criticId)
    {
        var reviews = _manager.GetReviewsOfCritic(criticId);
        if (reviews == null || !reviews.Any())
        {
            return NotFound();
        }
        return Ok(reviews);
    }
    
    [HttpGet]
    public IActionResult GetAllReviews()
    {
        var reviews = _manager.GetAllReviews();
        return Ok(reviews);
    }
    
    
    
    
    
    [HttpPost("{criticId:int}/reviews")]
    public ActionResult<NewReviewAssignmentDto> AddReviewAssignment(int criticId, NewReviewAssignmentDto reviewAssignmentDto)
    {
        _manager.AddReviewAssignment(reviewAssignmentDto.ReviewId, criticId, reviewAssignmentDto.Comments);
        return  CreatedAtAction("GetReviewsByCritic", new { criticId = criticId }, reviewAssignmentDto);
    }
}