using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.DAL.EF;

namespace Tests.IntegrationTests;

public class ManagerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    //Tests for  getting a review by id and adding a review
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;
    
    public ManagerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void GetReview_WithValidReviewId_ReturnsReview()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IManager>();
        var reviewId = 1;

        // Act
        Review review = manager.GetReview(reviewId);

        // Assert
        Assert.NotNull(review);
        Assert.Equal(reviewId, review.Id);
    }
    
    [Fact]
    public void GetReview_WithInValidReviewId_ShouldntReturnReview()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IManager>();
        var reviewId = -1;

        // Act
        Review review = manager.GetReview(reviewId);

        // Assert
        Assert.Null(review);
    }

    [Fact]
    public void AddReview_Should_validate_Success()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IManager>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var user = new IdentityUser { UserName = "test@test.com", Email = "test@test.com" };
        userManager.CreateAsync(user, "Test@123");
        var dataOwner = user.UserName;
        var testDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)); // Wrong date to trigger validation error
        
        // Assert
        Assert.Throws<ValidationException>(() =>
        {
            // Act
            manager.AddReview(1, 1, [1], "Tests", 5, testDate, "Online", dataOwner);
        });
    }
    
    [Fact]
    public void AddReview_Should_validate_Fail()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IManager>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var user = new IdentityUser { UserName = "test@test.com", Email = "test@test.com" };
        userManager.CreateAsync(user, "Test@123");
        var dataOwner = user.UserName;
        var testDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-3)); // Correct date to pass validation
        
        // Act
        var exception = Record.Exception(() =>
        {
            manager.AddReview(1, 1, [1], "Tests", 5, testDate, "Online", dataOwner);
        });

        // Assert
        Assert.Null(exception);
        
    }
    
    [Fact]
    public void AddReview_Should_Return_Created_Review()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IManager>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var user = new IdentityUser { UserName = "test@test.com", Email = "test@test.com" };
        userManager.CreateAsync(user, "Test@123");
        var dataOwner = user.UserName;
        var testDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-3));
        var  albumId = 1;
        var publisherId = 1;
        var criticIds = new List<int> { 1 };
        var title = "Great Album";
        var score = 5;
        var platform = "Online";
        
        // Act
        var createdReview = manager.AddReview(albumId, publisherId, criticIds, title, score, testDate, platform, dataOwner);
        
        // Assert
        Assert.NotNull(createdReview);
        Assert.InRange(createdReview.Id, 1, Int64.MaxValue);
        Assert.Equal(albumId, createdReview.AlbumId);
        Assert.Equal(publisherId, createdReview.PublisherId);
        Assert.Equal(title, createdReview.Title);
        Assert.Equal(score, createdReview.Rating);
        Assert.Equal(testDate, createdReview.PublishingDate);
        Assert.Equal(platform, createdReview.Platform);
        Assert.Equal(dataOwner, createdReview.User.UserName);
        
        var db = scope.ServiceProvider.GetService<ReviewManagementDbContext>();
        Assert.NotNull(db.Reviews.Find(createdReview.Id));
        
    }
}