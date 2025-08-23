using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReviewManagement.BL;
using ReviewManagement.UI.MVC.Models;

namespace ReviewManagement.UI.MVC.Controllers;

public class ReviewController : Controller
{
    private readonly IManager _manager;
    private readonly UserManager<IdentityUser> _userManager;
    
    public ReviewController(IManager manager, UserManager<IdentityUser> userManager)
    {
        _manager = manager;
        _userManager = userManager;
    }
    
    public ViewResult Index()
    {
        var reviews = _manager.GetAllReviewsWithAlbums();
        return View(reviews);
    }

    [HttpGet]
    public ViewResult Add()
    {
        var model = new NewReviewViewModel
        {
            Albums = _manager.GetAllAlbums()
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Title }),
            Critics = _manager.GetAllCritics()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
            Publishers = _manager.GetAllPublishers()
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
        };
        return View(model);
    }
    
    [Authorize]
    [HttpPost]
    //[ValidateAntiForgeryToken]
    //kunnen uitleggen hoe dat csrf wertk en waarom we dit moeten toevoegen
    public IActionResult Add(NewReviewViewModel newReview)
    {
        var dataOwner = _userManager.GetUserName(User);
        if (!ModelState.IsValid)
        {
            return View(newReview);
        }

        try
        {
            var review = _manager.AddReview(newReview.AlbumId, newReview.PublisherId, newReview.CriticIds ?? new List<int>(), 
                newReview.Title, newReview.Rating, DateOnly.FromDateTime(DateTime.Today), newReview.Platform, dataOwner);
            return RedirectToAction("Details", new { id = review.Id });
        }
        catch (Exception e)
        {
            ModelState.AddModelError(nameof(NewReviewViewModel.Rating), e.Message);
            return View(newReview);
        }
    }
    
    public ViewResult Details(int id)
    {
        var review = _manager.GetReviewWithCritics(id);
        return View(review);
    }

}