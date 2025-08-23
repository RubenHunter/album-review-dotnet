using Microsoft.AspNetCore.Identity;
using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL;

public interface IRepository
{
    // Album Methods
    //Create
    void CreateAlbum(Album album);
    //Read
    Album ReadAlbum(int id);
    IEnumerable<Album> ReadAllAlbums();
    IEnumerable<Album> ReadAlbumsByArtist(string artist);
    //Sprint 4 Eager Loading
    IEnumerable<Album> ReadAllAlbumsWithReviews();
    //Update
    void UpdateAlbum(Album album);
    //Delete
    //not needed
    
    
    // Critic Methods
    //Create
    void CreateCritic(Critic critic);
    //Read
    Critic ReadCritic(int id);
    IEnumerable<Critic> ReadAllCritics();
    IEnumerable<Critic> ReadCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth);
    //Sprint 4 Eager Loading
    IEnumerable<Critic> ReadAllCriticsWithReviewAssignments();
    //Update
    void UpdateCritic(Critic critic);
    //Delete
    //not needed

    // Review Methods
    //Create
    void CreateReview(Review review);
    //Read
    Review ReadReview(int id);
    IEnumerable<Review> ReadAllReviews();
    IEnumerable<Review> ReadReviewsByAlbum(int albumId);
    //Sprint 4 Eager Loading
    IEnumerable<Review> ReadAllReviewsWithCriticAndAlbum();
    IEnumerable<Review> ReadReviewsOfCritic(int criticId);
    //Sprint 5
    Review ReadReviewWithCritics(int id);
    IEnumerable<Review> ReadAllReviewsWithAlbums();
    //Update
    void UpdateReview(Review review);
    //Delete
    //not needed
    
    // Publisher Methods
    //Create
    void CreatePublisher(Publisher publisher);
    //Read
    Publisher ReadPublisher(int id);
    IEnumerable<Publisher> ReadAllPublishers();
    IEnumerable<Publisher> ReadPublishersByName(string name);
    //Update
    void UpdatePublisher(Publisher publisher);
    //Delete
    //not needed
    
    
    //ReviewAssignment Methods
    //Create
    void CreateReviewAssignment(ReviewAssignment reviewAssignment);
    //Read
    ReviewAssignment ReadReviewAssignment(int id);
    IEnumerable<ReviewAssignment> ReadAllReviewAssignments();
    //Update
    //Not needed
    
    //Delete
    void DeleteReviewAssignment(int reviewId, int criticId);
    
    
    //Sprint 7
    public IdentityUser ReadUser(string userId);
}