using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text.Json;
using ReviewManagement.DAL.EF;
using ReviewManagement.UI.MVC;

namespace Tests.IntegrationTests;

public class ReviewsControllerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    //test cases for PUT (update)
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;
    
    public ReviewsControllerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }
    
    //update rating as non-authenticated user
    [Fact]
    public void Update_ReviewRating_Should_Be_Unauthorized_If_Not_Authenticated()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = client.PutAsync("/api/reviews/1", null).Result;

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    //update rating as admin role
    [Fact]
    public void Update_ReviewRating_Should_Succeed_If_Admin()
    {
        //Arrange
        var client = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "x@kdg.be"),
                new Claim(ClaimTypes.Role, CustomIdentityConstants.AdminRoleName)
            )
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var updateDto = new { rating = 4 };
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(updateDto),
            Encoding.UTF8,
            "application/json");
        int reviewId = 1;
        string url = $"/api/reviews/{reviewId}";
        
        // Act
        var response = client.PutAsync(url, jsonContent).GetAwaiter().GetResult();
        var responseBodyAsString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        
        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(responseBodyAsString), "Response body is empty.");
        Assert.Contains("rating", responseBodyAsString, StringComparison.OrdinalIgnoreCase);
        
        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetService<ReviewManagementDbContext>();
        var updatedReview = dbCtx.Reviews.Find(reviewId);
        Assert.NotNull(updatedReview);
        Assert.Equal(4, updatedReview.Rating);
        
        _factory.SetAuthenticatedUser();
    }
    
    //upadate as mod (Owner)
    [Fact]
    public void Update_ReviewRating_Should_Succeed_If_Mod()
    {
        //Arrange
        var client = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "user1@kdg.be"),
                new Claim(ClaimTypes.Role, CustomIdentityConstants.UserRoleName)
            )
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var updateDto = new { rating = 4 };
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(updateDto),
            Encoding.UTF8,
            "application/json");
        int reviewId = 1;
        string url = $"/api/reviews/{reviewId}";
        
        // Act
        var response = client.PutAsync(url, jsonContent).GetAwaiter().GetResult();
        var responseBodyAsString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        
        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(responseBodyAsString), "Response body is empty.");
        Assert.Contains("rating", responseBodyAsString, StringComparison.OrdinalIgnoreCase);
        
        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetService<ReviewManagementDbContext>();
        var updatedReview = dbCtx.Reviews.Find(reviewId);
        Assert.NotNull(updatedReview);
        Assert.Equal(4, updatedReview.Rating);
        
        _factory.SetAuthenticatedUser();
    }
    
    //update as non-mod
    [Fact]
    public void Update_ReviewRating_Should_Be_Forbidden_If_NonModAndNonAdmiin()
    {
        //Arrange
        var client = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "user2@kdg.be") 
            )
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        
        var updateDto = new { rating = 4 };
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(updateDto),
            Encoding.UTF8,
            "application/json");
        int reviewId = 1;
        string url = $"/api/reviews/{reviewId}";
        
        // Act
        var response = client.PutAsync(url, jsonContent).GetAwaiter().GetResult();

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    
    //update with invalid rating
    [Fact]
    public void Update_ReviewRating_Should_Be_BadRequest_If_Invalid_Rating()
    {
        //Arrange
        var client = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "user1@kdg.be"),
                new Claim(ClaimTypes.Role, CustomIdentityConstants.UserRoleName)
            )
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var updateDto = new { rating = 500 }; //invalid rating
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(updateDto),
            Encoding.UTF8,
            "application/json");
        int reviewId = 1;
        string url = $"/api/reviews/{reviewId}";
        
        // Act
        var response = client.PutAsync(url, jsonContent).GetAwaiter().GetResult();
        var responseBodyAsString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        
        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(responseBodyAsString), "Response body is empty.");
        Assert.Contains("rating", responseBodyAsString, StringComparison.OrdinalIgnoreCase);
        
        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetService<ReviewManagementDbContext>();
        var updatedReview = dbCtx.Reviews.Find(reviewId);
        Assert.NotNull(updatedReview);
        Assert.NotEqual(500, updatedReview.Rating);
        
        _factory.SetAuthenticatedUser();
    }
}