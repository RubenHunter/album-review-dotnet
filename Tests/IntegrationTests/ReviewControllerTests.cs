using System.Net;
using System.Security.Claims;

namespace Tests.IntegrationTests;

public class ReviewControllerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    //Tests to check if the update button appears only for the mods
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;
    
    public ReviewControllerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }

    //Update button shows up
    [Fact]
    public void GetReviewDetails_AsMod_ShowsUpdateRatingBtn()
    {
        // Arrange
        var httpClient = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "user1@kdg.be"))
            .CreateClient();
        
        int reviewId = 1;
        string url = $"/Review/Details/{reviewId}";
        
        //Act
        var response = httpClient.GetAsync(url).GetAwaiter().GetResult();
        string responseBodyAsString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        
        // Assert
        Assert.Equal(HttpStatusCode.OK.ToString(), response.StatusCode.ToString());        
        Assert.Contains("updateRatingBtn", responseBodyAsString);
        Assert.Contains("ratingInput", responseBodyAsString);
        
        _factory.SetAuthenticatedUser();
    }
    
    //Update button doesnt show up
    [Fact]
    public void GetReviewDetails_AsNonMod_DoesntShowUpdateRatingBtn()
    {
        // Arrange
        var httpClient = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "user2@kdg.be"))
            .CreateClient();
        
        int reviewId = 1;
        string url = $"/Review/Details/{reviewId}";
        
        //Act
        var response = httpClient.GetAsync(url).GetAwaiter().GetResult();
        string responseBodyAsString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);        
        Assert.DoesNotContain("updateRatingBtn", responseBodyAsString);
        Assert.DoesNotContain("ratingInput", responseBodyAsString);
        
        _factory.SetAuthenticatedUser();
    }
    
}