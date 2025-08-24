using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.UI.MVC;
using ReviewManagement.UI.MVC.Controllers;
using ReviewManagement.UI.MVC.Controllers.Api;
using ReviewManagement.UI.MVC.Models;
using ReviewManagement.UI.MVC.Models.Dto;

namespace Tests.UnitTests;

public class ReviewControllerTests
{
    private readonly Mock<IManager> _manager;
    private readonly ReviewController _controller;
    private readonly ReviewsController _apiController;
    
    public ReviewControllerTests()
    {
        _manager = new Mock<IManager>();
        _controller = new ReviewController(_manager.Object, GetMockUserManager<IdentityUser>().Object);
        _apiController = new ReviewsController(_manager.Object);
    }
    
    [Fact]
    public void AddReview_Should_Redirect_To_Details_On_Success()
    {
        // Arrange
        var newReview = new NewReviewViewModel()
        {
            AlbumId = 1,
            PublisherId = 1,
            CriticIds = new List<int> { 1, 2 },
            Title = "Great Album",
            Rating = 9,
            Platform = "Spotify"
        };
        var user = "user1@kdg.be";
        var claims = new List<Claim> { new Claim(ClaimTypes.Name, user) };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var userManagerMock = GetMockUserManager<IdentityUser>();
        userManagerMock.Setup(um => um.GetUserName(It.IsAny<ClaimsPrincipal>())).Returns(user);

        var controller = new ReviewController(_manager.Object, userManagerMock.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };

        var createdReview = new Review { Id = 1, Title = newReview.Title };
        _manager.Setup(mgr => mgr.AddReview(
            newReview.AlbumId,
            newReview.PublisherId,
            newReview.CriticIds,
            newReview.Title,
            newReview.Rating,
            DateOnly.FromDateTime(DateTime.Today),
            newReview.Platform,
            user)).Returns(createdReview).Verifiable();

        controller.ModelState.Clear();

        // Act
        var result = controller.Add(newReview);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirectResult.ActionName);
        Assert.Equal(createdReview.Id, redirectResult.RouteValues["id"]);
        _manager.Verify(mgr => mgr.AddReview(
            newReview.AlbumId,
            newReview.PublisherId,
            newReview.CriticIds,
            newReview.Title,
            newReview.Rating,
            DateOnly.FromDateTime(DateTime.Today),
            newReview.Platform,
            user), Times.Once);
    }

    [Fact]
    public void AddReview_Should_Stay_On_Add_Page_If_ModelState_Is_Invalid()
    {
        // Arrange
        _controller.ModelState.AddModelError("Title", "Required");

        var newReview = new NewReviewViewModel
        {
            AlbumId = 1,
            PublisherId = 1,
            CriticIds = new List<int> { 1, 2 },
            Title = "", // Invalid title
            Rating = 9,
            Platform = "Spotify"
        };
        
        // Act
        var result = _controller.Add(newReview);
        
        // Assert
        Assert.IsType<ViewResult>(result);
        var viewResult = (ViewResult)result;
        Assert.Null(viewResult.ViewName);
        Assert.NotNull(viewResult.ViewData);
        Assert.False(_controller.ModelState.IsValid);

        _manager.Verify(mgr => mgr.AddReview(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<List<int>>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<DateOnly>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact] public void UpdateRating_AsAdmin_Should_Update_Rating()
    {
        // Arrange
        var reviewId = 1;
        var updateDto = new UpdateReviewDto { Rating = 8 };
        var existingReview = new Review
        {
            Id = reviewId,
            Rating = 5,
            User = new IdentityUser { UserName = "user1@kdg.be" }
        };

        _manager.Setup(m => m.GetReview(reviewId))
            .Returns(existingReview)
            .Verifiable();

        _manager.Setup(m => m.GetReviewWithCritics(reviewId))
            .Returns(existingReview)
            .Verifiable();

        _manager.Setup(m => m.ChangeReview(It.IsAny<Review>()))
            .Verifiable();

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.Name, "x@kdg.be"),
            new Claim(ClaimTypes.Role, CustomIdentityConstants.AdminRoleName)
        }));

        _apiController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        // Act
        var result = _apiController.UpdateReview(reviewId, updateDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        _manager.Verify(m => m.GetReview(reviewId), Times.Once);
        _manager.Verify(m => m.ChangeReview(It.Is<Review>(r => r.Rating == updateDto.Rating)), Times.Once);
    }

    [Fact]
    public void UpdateRating_AsNonAdmin_Should_ReturnForbid()
    {
        // Arrange
        var reviewId = 1;
        var updateDto = new UpdateReviewDto { Rating = 8 };
        var existingReview = new Review
        {
            Id = reviewId,
            Rating = 5,
            User = new IdentityUser { UserName = "user1@kdg.be" }
        };

        _manager.Setup(m => m.GetReview(reviewId))
            .Returns(existingReview)
            .Verifiable();

        _manager.Setup(m => m.GetReviewWithCritics(reviewId))
            .Returns(existingReview)
            .Verifiable();

        _manager.Setup(m => m.ChangeReview(It.IsAny<Review>()))
            .Verifiable();

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.Name, "x@kdg.be"),
        }));

        _apiController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        // Act
        var result = _apiController.UpdateReview(reviewId, updateDto);

        // Assert
        Assert.IsType<ForbidResult>(result);
        _manager.Verify(m => m.GetReview(reviewId), Times.Once);
        _manager.Verify(m => m.ChangeReview(It.IsAny<Review>()), Times.Never);
    }
    private Mock<UserManager<TUser>> GetMockUserManager<TUser>()
        where TUser : class
    {
        var userManagerMock = new Mock<UserManager<TUser>>(
            new Mock<IUserStore<TUser>>().Object,
            new Mock<IOptions<IdentityOptions>>().Object,
            new Mock<IPasswordHasher<TUser>>().Object,
            new IUserValidator<TUser>[0],
            new IPasswordValidator<TUser>[0],
            new Mock<ILookupNormalizer>().Object,
            new Mock<IdentityErrorDescriber>().Object,
            new Mock<IServiceProvider>().Object,
            new Mock<ILogger<UserManager<TUser>>>().Object);

        return userManagerMock;
    }
}