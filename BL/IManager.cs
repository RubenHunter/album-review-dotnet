using System.Collections;
using ReviewManagement.BL.Domain;

namespace ReviewManagement.BL;

public interface IManager
{
    // Album Methods
    //Add
    Album AddAlbum(string title, string artist, AlbumType albumType, DateOnly releaseDate, int duration, int numberOfTracks, double firstWeekSales, int? ratingAOTY);
    //Get
    Album GetAlbum(int id);
    IEnumerable<Album> GetAllAlbums();
    IEnumerable<Album> GetAlbumsByArtist(string artist);
    //Sprint 4 Eager Loading
    IEnumerable<Album> GetAllAlbumsWithReviews();
    //Change
    void ChangeAlbum(Album album);
    //Remove
    //not needed
    
    // Critic Methods
    //Add
    Critic AddCritic(string name, char gender, int age, string country, DateOnly dateOfBirth);
    //Get
    Critic GetCritic(int id);
    IEnumerable<Critic> GetAllCritics();
    IEnumerable<Critic> GetCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth);
    //Sprint 4 Eager Loading
    IEnumerable<Critic> GetAllCriticsWithReviewAssignments();
    //Change
    void ChangeCritic(Critic critic);
    //Remove
    //not needed

    // Review Methods
    //Add
    Review AddReview(int albumId, int publisherId,List<int> criticIds, string title, int? rating, DateOnly publishingDate, string platform, string dataOwner);
    //Get
    Review GetReview(int id);
    IEnumerable<Review> GetAllReviews();
    IEnumerable<Review> GetReviewsByAlbum(int albumId);
    //Sprint 4 Eager Loading
    IEnumerable<Review> GetAllReviewsWithCriticAndAlbum();
    IEnumerable<Review> GetReviewsOfCritic(int criticId);
    //Sprint 5
    Review GetReviewWithCritics(int id);
    IEnumerable<Review> GetAllReviewsWithAlbums();
    //Change
    void ChangeReview(Review review);
    //Remove
    //not needed
    
    //Publisher Methods
    //Add
    Publisher AddPublisher(string name, decimal marketValue, string ceoName, int yearFounded, string registeredAddress, int numberOfEmployees, string country);
    //Get
    Publisher GetPublisher(int id);
    IEnumerable<Publisher> GetAllPublishers();
    IEnumerable<Publisher> GetPublishersByName(string name);
    //Change
    void ChangePublisher(Publisher publisher);
    //Remove
    //not needed
    
    //ReviewAssignment Methods
    //Add
    ReviewAssignment AddReviewAssignment(int reviewId, int criticId, string comments );
    //Get
    ReviewAssignment GetReviewAssignment(int id);
    IEnumerable<ReviewAssignment> GetAllReviewAssignments();
    //Change
    //not needed (maybe later for editing comments)
    
    //Remove
    void RemoveReviewAssignment(int reviewId, int criticId);
    
}