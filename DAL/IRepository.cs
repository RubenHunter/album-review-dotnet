using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL;

public interface IRepository
{
    //4 methods each
    
    // Album Methods
    Album ReadAlbum(int id);
    IEnumerable<Album> ReadAllAlbums();
    IEnumerable<Album> ReadAlbumsByArtist(string artist);
    void CreateAlbum(Album album);

    // Critic Methods
    Critic ReadCritic(int id);
    IEnumerable<Critic> ReadAllCritics();
    IEnumerable<Critic> ReadCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth);
    void CreateCritic(Critic critic);

    // Review Methods
    Review ReadReview(int id);
    IEnumerable<Review> ReadAllReviews();
    IEnumerable<Review> ReadReviewsByAlbum(int albumId);
    void CreateReview(Review review);
}