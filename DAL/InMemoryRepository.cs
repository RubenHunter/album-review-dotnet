using Microsoft.AspNetCore.Identity;
using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static List<Album> _Albums = new List<Album>();
    private static List<Critic> _Critics = new List<Critic>();
    private static List<Review> _Reviews = new List<Review>();
    private static List<ReviewAssignment> _ReviewAssignments = new List<ReviewAssignment>();
    private static List<Publisher> _Publishers = new List<Publisher>();
    
    public InMemoryRepository()
    {
        // Initialize lists if not already initialized
        if (!_Albums.Any() && !_Critics.Any() && !_Reviews.Any())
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

        _Critics.AddRange(new List<Critic> { critic1, critic2, critic3, critic4 });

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

        _Albums.AddRange(new List<Album> { album1, album2, album3, album4 });

        // Create Publishers
        var publisher1 = new Publisher
        {
            Id = 1,
            Name = "Rolling Stone",
            MarketValue = 50000000m,
            CEOName = "Gus Wenner",
            YearFounded = 1967,
            RegisteredAddress = "1290 Avenue of the Americas, New York, NY 10104, USA",
            NumberOfEmployees = 200,
            Country = "USA"
        };

        var publisher2 = new Publisher
        {
            Id = 2,
            Name = "NME",
            MarketValue = 30000000m,
            CEOName = "Paul Cheal",
            YearFounded = 1952,
            RegisteredAddress = "1 Golden Square, London W1F 9DJ, UK",
            NumberOfEmployees = 150,
            Country = "UK"
        };

        var publisher3 = new Publisher
        {
            Id = 3,
            Name = "Pitchfork",
            MarketValue = 20000000m,
            CEOName = "Chris Kaskie",
            YearFounded = 1995,
            RegisteredAddress = "4 Times Square, New York, NY 10036, USA",
            NumberOfEmployees = 100,
            Country = "USA"
        };

        var publisher4 = new Publisher
        {
            Id = 4,
            Name = "Billboard",
            MarketValue = 60000000m,
            CEOName = "Mike Van",
            YearFounded = 1894,
            RegisteredAddress = "1540 Broadway, New York, NY 10036, USA",
            NumberOfEmployees = 250,
            Country = "USA"
        };

        var publisher5 = new Publisher
        {
            Id = 5,
            Name = "Spin",
            MarketValue = 15000000m,
            CEOName = "Jimmy Hutcheson",
            YearFounded = 1985,
            RegisteredAddress = "475 Park Avenue South, New York, NY 10016, USA",
            NumberOfEmployees = 80,
            Country = "USA"
        };
        
        _Publishers.AddRange(new List<Publisher> { publisher1, publisher2, publisher3, publisher4, publisher5 });
        
        // Create Reviews
        var review1 = new Review
        {
            Album = album1,
            Publisher = publisher1,
            Title = "A Timeless Classic",
            Rating = 10,
            PublishingDate = new DateOnly(1973, 4, 1),
            Platform = "Print",
        };
        var review2 = new Review
        {
            Album = album2,
            Publisher = publisher2,
            Title = "A Masterpiece",
            Rating = 9,
            PublishingDate = new DateOnly(1969, 10, 1),
            Platform = "Print",
        };
        var review3 = new Review
        {
            Album = album3,
            Publisher = publisher3,
            Title = "The Best Selling Album of All Time",
            Rating = 10,
            PublishingDate = new DateOnly(1982, 12, 1),
            Platform = "Print",
        };
        var review4 = new Review
        {
            Album = album4,
            Publisher = publisher4,
            Title = "Rock and Roll at its Finest",
            Rating = 9,
            PublishingDate = new DateOnly(1980, 8, 1),
            Platform = "Print",
        };

        _Reviews.AddRange(new List<Review> { review1, review2, review3, review4 });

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

        _ReviewAssignments.AddRange(new List<ReviewAssignment>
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
    //Create
    public void CreateAlbum(Album album)
    {
        album.Id = _Albums.Count + 1;
        _Albums.Add(album);
    }
    //Read
    public Album ReadAlbum(int id)
    {
        return _Albums.FirstOrDefault(a => a.Id == id);
    }
    public IEnumerable<Album> ReadAllAlbums()
    {
        return _Albums;
    }
    public IEnumerable<Album> ReadAlbumsByArtist(string artist)
    {
        return _Albums.Where(a => a.Artist.Equals(artist, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<Album> ReadAllAlbumsWithReviews()
    {
        throw new NotImplementedException();
    }

    //Update
    public void UpdateAlbum(Album album)
    {
        var existingAlbum = ReadAlbum(album.Id);
        if (existingAlbum == null) return;
        existingAlbum.Title = album.Title;
        existingAlbum.Artist = album.Artist;
        existingAlbum.AlbumType = album.AlbumType;
        existingAlbum.ReleaseDate = album.ReleaseDate;
        existingAlbum.Duration = album.Duration;
        existingAlbum.NumberOfTracks = album.NumberOfTracks;
        existingAlbum.FirstWeekSales = album.FirstWeekSales;
        existingAlbum.RatingAOTY = album.RatingAOTY;
    }
    //Delete
    //not needed
    

    // Critic Methods
    //Create
    public void CreateCritic(Critic critic)
    {
        critic.Id = _Critics.Count + 1;
        _Critics.Add(critic);
    }
    //Read
    public Critic ReadCritic(int id)
    {
        return _Critics.FirstOrDefault(c => c.Id == id);
    }
    public IEnumerable<Critic> ReadAllCritics()
    {
        return _Critics;
    }
    public IEnumerable<Critic> ReadCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth)
    {
        var query = _Critics.AsQueryable();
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
    
    public IEnumerable<Critic> ReadAllCriticsWithReviewAssignments()
    {
        throw new NotImplementedException();
    }

    //Update
    public void UpdateCritic(Critic critic)
    {
        var existingCritic = ReadCritic(critic.Id);
        if (existingCritic == null) return;
        existingCritic.Name = critic.Name;
        existingCritic.DateOfBirth = critic.DateOfBirth;
        existingCritic.Age = critic.Age;
        existingCritic.Country = critic.Country;
        existingCritic.Gender = critic.Gender;
    }
    //Delete
    //not needed
    

    // Review Methods
    //Create
    public void CreateReview(Review review)
    {
        review.Id = _Reviews.Count + 1;
        _Reviews.Add(review);
    }
    //Read
    public Review ReadReview(int id)
    {
        return _Reviews.FirstOrDefault(r => r.Id == id);
    }
    public IEnumerable<Review> ReadAllReviews()
    {
        return _Reviews;
    }
    public IEnumerable<Review> ReadReviewsByAlbum(int albumId)
    {
        return _Reviews.Where(r => r.Album.Id == albumId);
    }

    public IEnumerable<Review> ReadAllReviewsWithCriticAndAlbum()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Review> ReadReviewsOfCritic(int criticId)
    {
        throw new NotImplementedException();
    }

    public Review ReadReviewWithCritics(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Review> ReadAllReviewsWithAlbums()
    {
        throw new NotImplementedException();
    }

    //Update
    public void UpdateReview(Review review)
    {
        var existingReview = ReadReview(review.Id);
        if (existingReview == null) return;
        //Eigenlijk alleen maar rating update nodig maar voor de zekerheid.
        existingReview.Title = review.Title;
        existingReview.Rating = review.Rating;
        existingReview.PublishingDate = review.PublishingDate;
        existingReview.Platform = review.Platform;
    }
    //Delete
    //not needed
    
    // Publisher Methods
    //Create
    public void CreatePublisher(Publisher publisher)
    {
        publisher.Id = _Publishers.Count + 1;
        _Publishers.Add(publisher);
    }
    //Read
    public Publisher ReadPublisher(int id)
    {
        return _Publishers.FirstOrDefault(p => p.Id == id);
    }
    public IEnumerable<Publisher> ReadAllPublishers()
    {
        return _Publishers;
    }
    public IEnumerable<Publisher> ReadPublishersByName(string name)
    {
        return _Publishers.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
    }
    //Update
    public void UpdatePublisher(Publisher publisher)
    {
        var existingPublisher = ReadPublisher(publisher.Id);
        if (existingPublisher == null) return;
        existingPublisher.Name = publisher.Name;
        existingPublisher.Country = publisher.Country;
        existingPublisher.MarketValue = publisher.MarketValue;
        existingPublisher.CEOName = publisher.CEOName;
        existingPublisher.YearFounded = publisher.YearFounded;
        existingPublisher.RegisteredAddress = publisher.RegisteredAddress;
        existingPublisher.NumberOfEmployees = publisher.NumberOfEmployees;
    }
    //Delete
    //not needed
    
    // ReviewAssignment Methods
    //Create
    public void CreateReviewAssignment(ReviewAssignment reviewAssignment)
    {
        reviewAssignment.Id = _ReviewAssignments.Count + 1;
        _ReviewAssignments.Add(reviewAssignment);
    }
    //Read
    public ReviewAssignment ReadReviewAssignment(int id)
    {
        return _ReviewAssignments.FirstOrDefault(ra => ra.Id == id);
    }
    public IEnumerable<ReviewAssignment> ReadAllReviewAssignments()
    {
        return _ReviewAssignments;
    }
    //Update
    //Not needed
    
    //Delete
    public void DeleteReviewAssignment(int reviewId, int criticId)
    {
        var reviewAssignment = _ReviewAssignments
            .FirstOrDefault(ra => ra.Review.Id == reviewId && ra.Critic.Id == criticId);
        if (reviewAssignment != null)
        {
            _ReviewAssignments.Remove(reviewAssignment);
        }
    }

    public IdentityUser ReadUser(string userId)
    {
        throw new NotImplementedException();
    }
}
