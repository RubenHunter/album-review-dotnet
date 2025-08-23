using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using ReviewManagement.BL;
using ReviewManagement.UI.MVC.Models.Dto;

namespace ReviewManagement.UI.MVC.Controllers.Api;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IManager _manager;
    
    public ReviewsController(IManager manager)
    {
        _manager = manager;
    }
    
    [Authorize]
    [HttpPut("{id}")]
    public IActionResult UpdateReview(int id, [FromBody] UpdateReviewDto updateDto)
    {
        var review = _manager.GetReview(id);
        if (review == null)
        {
            return NotFound(new { message = "Review niet gevonden." });
        }

        if (review.User.UserName != User.Identity?.Name && !User.IsInRole(CustomIdentityConstants.AdminRoleName))
        {
            return Forbid();
        }

        review.Rating = updateDto.Rating;
        _manager.ChangeReview(review);
        return Ok(new { message = "Rating succesvol bijgewerkt.", newRating = review.Rating });
    }
}