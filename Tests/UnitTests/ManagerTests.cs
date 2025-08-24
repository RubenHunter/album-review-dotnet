using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Moq;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
using ReviewManagement.DAL;

namespace Tests.UnitTests;

public class ManagerTests
{
    private readonly IManager _manager;
    private readonly Mock<IRepository> _repositoryMock;

    public ManagerTests()
    {
        _repositoryMock = new Mock<IRepository>();
        _manager = new Manager(_repositoryMock.Object);
    }

    [Fact]
    public void AddPublisher_Should_Reject_Invalid_Fields()
    {
        // Arrange
        string name = ""; // Invalid name
        decimal marketVallue = 1000000m;
        string country = "USA";
        int foundedYear = 2020;
        string registeredAddress = "123 Main St";
        int employees = 5000;
        string ceoName = "John Doe";

        //Act
        var action = () =>
            _manager.AddPublisher(name, marketVallue, ceoName, foundedYear, registeredAddress, employees, country);

        // Assert
        Assert.Throws<ValidationException>(action);
        _repositoryMock.Verify(repo => repo.CreatePublisher(It.IsAny<Publisher>()), Times.Never);
    }
    
    [Fact]
    public void AddPublisher_Should_Accept_Valid_Fields()
    {
        // Arrange
        string name = "A special Publisher"; // valid name
        decimal marketVallue = 1000000m;
        string country = "USA";
        int foundedYear = 2020;
        string registeredAddress = "123 Main St";
        int employees = 5000;
        string ceoName = "John Doe";

        //Act
        var createdPublisher =  _manager.AddPublisher(name, marketVallue, ceoName, foundedYear, registeredAddress, employees, country);

        // Assert
        _repositoryMock.Verify(repo => repo.CreatePublisher(It.Is<Publisher>(
            publisher => publisher.Name == createdPublisher.Name &&
                         publisher.MarketValue == createdPublisher.MarketValue &&
                         publisher.Country == createdPublisher.Country &&
                         publisher.YearFounded == createdPublisher.YearFounded &&
                         publisher.RegisteredAddress == createdPublisher.RegisteredAddress &&
                         publisher.NumberOfEmployees == createdPublisher.NumberOfEmployees &&
                         publisher.CEOName == createdPublisher.CEOName
            )), Times.Once);
    }

    [Fact]
    public void AddReview_Should_Accept_Null_Rating()
    {
        // Arrange
        _repositoryMock.Setup(repo => repo.ReadUser("user1@kdg.be"))
            .Returns(new IdentityUser());

        int albumId = 1;
        int publisherId = 1;
        List<int> criticIds = new List<int> { 1 };
        string title = "Great Game";
        int? rating = null; // Null rating
        DateOnly reviewDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1)); // Valid past date
        string platform = "Online";
        string dataOwner = "user1@kdg.be";

        _repositoryMock.Setup(repo => repo.ReadAlbum(albumId))
            .Returns(new Album { Id = albumId });

        _repositoryMock.Setup(repo => repo.ReadPublisher(publisherId))
            .Returns(new Publisher { Id = publisherId });

        _repositoryMock.Setup(repo => repo.ReadCritic(It.IsAny<int>()))
            .Returns((int id) => new Critic { Id = id });
        
        // Act
        var createdReview = _manager.AddReview(albumId, publisherId, criticIds, title, rating, reviewDate, platform,
            dataOwner);

        // Assert
        _repositoryMock.Verify(repo => repo.CreateReview(It.Is<Review>(
            review => review.AlbumId == createdReview.AlbumId &&
                      review.PublisherId == createdReview.PublisherId &&
                      review.Title == createdReview.Title &&
                      review.Rating == createdReview.Rating &&
                      review.PublishingDate == createdReview.PublishingDate &&
                      review.Platform == createdReview.Platform &&
                      review.User.UserName == createdReview.User.UserName
        )), Times.Once);
    }

    [Fact]
    public void AddReview_Should_Reject_Future_Date()
    {
        // Arrange
        _repositoryMock.Setup(repo => repo.ReadUser("user1@kdg.be"))
            .Returns(new IdentityUser());

        int albumId = 1;
        int publisherId = 1;
        List<int> criticIds = new List<int> { 1 };
        string title = "Great Game";
        int? rating = null; // Null rating
        DateOnly reviewDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5)); // Invalid date
        string platform = "Online";
        string dataOwner = "user1@kdg.be";

        _repositoryMock.Setup(repo => repo.ReadAlbum(albumId))
            .Returns(new Album { Id = albumId });

        _repositoryMock.Setup(repo => repo.ReadPublisher(publisherId))
            .Returns(new Publisher { Id = publisherId });

        _repositoryMock.Setup(repo => repo.ReadCritic(It.IsAny<int>()))
            .Returns((int id) => new Critic { Id = id });

        // Act
        var action = () => _manager.AddReview(albumId, publisherId, criticIds, title, rating, reviewDate, platform,
            dataOwner);

        // Assert
        Assert.Throws<ValidationException>(action);
        _repositoryMock.Verify(repo => repo.CreateReview(It.IsAny<Review>()), Times.Never);
    }
}