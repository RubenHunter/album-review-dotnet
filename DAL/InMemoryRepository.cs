using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static List<Album> Albums = new List<Album>();
    private static List<Critic> Critics = new List<Critic>();
    private static List<Review> Reviews = new List<Review>();
    private static List<ReviewAssignment> ReviewAssignments = new List<ReviewAssignment>();
    
    public InMemoryRepository()
    {
        // Initialize lists if not already initialized
        if (!Albums.Any() && !Critics.Any() && !Reviews.Any())
        {
            Seed();
        }
    }

    public static void Seed()
    {
        // Create Critics
        var critic1 = new Critic
        {
            Id = 1,
            Name = "Alice Johnson",
            Gender = 'F',
            Age = 35,
            Country = "USA",
            DateOfBirth = new DateOnly(1989, 5, 21)
        };

        var critic2 = new Critic
        {
            Id = 2,
            Name = "Bob Smith",
            Gender = 'M',
            Age = 42,
            Country = "UK",
            DateOfBirth = new DateOnly(1982, 8, 14)
        };

        var critic3 = new Critic
        {
            Id = 3,
            Name = "Charlie Davis",
            Gender = 'M',
            Age = 29,
            Country = "Canada",
            DateOfBirth = new DateOnly(1995, 3, 10)
        };

        var critic4 = new Critic
        {
            Id = 4,
            Name = "Diana Prince",
            Gender = 'F',
            Age = 31,
            Country = "Australia",
            DateOfBirth = new DateOnly(1993, 11, 5)
        };

        Critics.AddRange(new List<Critic> { critic1, critic2, critic3, critic4 });

        // Create Albums
        var album1 = new Album
        {
            Id = 1,
            Title = "Echoes of Silence",
            Artist = "The Weeknd",
            AlbumType = AlbumType.Studio,
            ReleaseDate = new DateOnly(2011, 12, 21),
            Duration = 55,
            NumberOfTracks = 14,
            FirstWeekSales = 500.5,
            RatingAOTY = 8
        };

        var album2 = new Album
        {
            Id = 2,
            Title = "Live at Wembley",
            Artist = "Queen",
            AlbumType = AlbumType.Live,
            ReleaseDate = new DateOnly(1986, 6, 30),
            Duration = 150,
            NumberOfTracks = 22,
            FirstWeekSales = 1000.0,
            RatingAOTY = null
        };

        var album3 = new Album
        {
            Id = 3,
            Title = "Greatest Hits",
            Artist = "Elvis Presley",
            AlbumType = AlbumType.Compilation,
            ReleaseDate = new DateOnly(2002, 11, 5),
            Duration = 90,
            NumberOfTracks = 20,
            FirstWeekSales = 750.3,
            RatingAOTY = 9
        };

        var album4 = new Album
        {
            Id = 4,
            Title = "The Rising",
            Artist = "Bruce Springsteen",
            AlbumType = AlbumType.Studio,
            ReleaseDate = new DateOnly(2002, 7, 30),
            Duration = 120,
            NumberOfTracks = 18,
            FirstWeekSales = 650.0,
            RatingAOTY = 7
        };

        Albums.AddRange(new List<Album> { album1, album2, album3, album4 });

        // Create Reviews
        var review1 = new Review
        {
            Id = 1,
            Album = album1,
            Title = "A masterpiece of modern music.",
            Rating = 9,
            PublishingDate = new DateOnly(2011, 12, 25),
            Platform = "Rolling Stone"
        };

        var review2 = new Review
        {
            Id = 2,
            Album = album2,
            Title = "An electrifying live performance.",
            Rating = 8,
            PublishingDate = new DateOnly(1986, 7, 1),
            Platform = "NME"
        };

        var review3 = new Review
        {
            Id = 3,
            Album = album3,
            Title = "Great collection of hits.",
            Rating = null, // Nullable Rating
            PublishingDate = new DateOnly(2002, 11, 10),
            Platform = "AllMusic"
        };

        var review4 = new Review
        {
            Id = 4,
            Album = album4,
            Title = "Solid rock album.",
            Rating = 7,
            PublishingDate = new DateOnly(2002, 8, 1),
            Platform = "Blender"
        };

        Reviews.AddRange(new List<Review> { review1, review2, review3, review4 });

        // Create ReviewAssignments
        var reviewAssignment1 = new ReviewAssignment
            { Id = 1, Review = review1, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Excellent" };
        var reviewAssignment2 = new ReviewAssignment
            { Id = 2, Review = review1, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Very Good" };
        var reviewAssignment3 = new ReviewAssignment
            { Id = 3, Review = review2, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Good" };
        var reviewAssignment4 = new ReviewAssignment
            { Id = 4, Review = review3, Critic = critic4, ReviewDate = DateTime.Now, Comments = "Great" };
        var reviewAssignment5 = new ReviewAssignment
            { Id = 5, Review = review4, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Solid" };
        var reviewAssignment6 = new ReviewAssignment
            { Id = 6, Review = review4, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Rocking" };

        ReviewAssignments.AddRange(new List<ReviewAssignment>
        {
            reviewAssignment1, reviewAssignment2, reviewAssignment3, reviewAssignment4, reviewAssignment5,
            reviewAssignment6
        });

        // Link Reviews to Albums
        album1.Reviews.Add(review1);
        album2.Reviews.Add(review2);
        album3.Reviews.Add(review3);
        album4.Reviews.Add(review4);
    }
    // Album Methods
    public Album ReadAlbum(int id)
    {
        return Albums.FirstOrDefault(a => a.Id == id);
    }

    public IEnumerable<Album> ReadAllAlbums()
    {
        return Albums;
    }

    public IEnumerable<Album> ReadAlbumsByArtist(string artist)
    {
        return Albums.Where(a => a.Artist.Equals(artist, StringComparison.OrdinalIgnoreCase));
    }

    public void CreateAlbum(Album album)
    {
        album.Id = Albums.Count + 1;
        Albums.Add(album);
    }

    // Critic Methods
    public Critic ReadCritic(int id)
    {
        return Critics.FirstOrDefault(c => c.Id == id);
    }

    public IEnumerable<Critic> ReadAllCritics()
    {
        return Critics;
    }

    public IEnumerable<Critic> ReadCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth)
    {
        var query = Critics.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        if (dateOfBirth.HasValue)
        {
            query = query.Where(c => c.DateOfBirth == dateOfBirth.Value);
        }

        return query;
    }

    public void CreateCritic(Critic critic)
    {
        critic.Id = Critics.Count + 1;
        Critics.Add(critic);
    }

    // Review Methods
    public Review ReadReview(int id)
    {
        return Reviews.FirstOrDefault(r => r.Id == id);
    }

    public IEnumerable<Review> ReadAllReviews()
    {
        return Reviews;
    }

    public IEnumerable<Review> ReadReviewsByAlbum(int albumId)
    {
        return Reviews.Where(r => r.Album.Id == albumId);
    }

    public void CreateReview(Review review)
    {
        review.Id = Reviews.Count + 1;
        Reviews.Add(review);
    }
}
