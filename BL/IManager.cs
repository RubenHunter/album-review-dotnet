using ReviewManagement.BL.Domain;

namespace ReviewManagement.BL;

public interface IManager
{
    // Album Methods
    Album GetAlbum(int id);
    IEnumerable<Album> GetAllAlbums();
    IEnumerable<Album> GetAlbumsByArtist(string artist);
    Album AddAlbum(string title, string artist, AlbumType albumType, DateOnly releaseDate, int duration, int numberOfTracks, double firstWeekSales, int? ratingAOTY);

    // Critic Methods
    Critic GetCritic(int id);
    IEnumerable<Critic> GetAllCritics();
    IEnumerable<Critic> GetCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth);
    Critic AddCritic(string name, char gender, int age, string country, DateOnly dateOfBirth);

    // Review Methods
    Review GetReview(int id);
    IEnumerable<Review> GetAllReviews();
    IEnumerable<Review> GetReviewsByAlbum(int albumId);
    Review AddReview(int albumId, List<int> criticIds, string title, int? rating, DateOnly publishingDate, string platform);

}