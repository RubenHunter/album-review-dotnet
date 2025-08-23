using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL.EF;

public class Repository: IRepository
{
    private readonly ReviewManagementDbContext _context;
    
    public Repository(ReviewManagementDbContext context)
    {
        _context = context;
    }
    
    /**
     * Album Methods
     */
    //Create
    public void CreateAlbum(Album album)
    {
        _context.Albums.Add(album);
        _context.SaveChanges();
    }
    //Read
    public Album ReadAlbum(int id)
    {
        var album = _context.Albums.SingleOrDefault(album => album.Id == id);
        return album;
    }
    public IEnumerable<Album> ReadAllAlbums()
    {
        var albums = _context.Albums.ToList();
        return albums;
    }
    public IEnumerable<Album> ReadAlbumsByArtist(string artist)
    {
        var albums = _context.Albums.Where(album => album.Artist.Contains(artist)).ToList();
        return albums;
    }
    //Sprint 4 Eager Loading
    public IEnumerable<Album> ReadAllAlbumsWithReviews()
    {
        var albums = _context.Albums
            .Include(album => album.Reviews)
            .ToList();
        return albums;
    }
    //Update
    public void UpdateAlbum(Album album)
    {
        _context.Albums.Update(album);
        _context.SaveChanges();
    }
    //Delete
    //not needed
    
    /**
     * Critic Methods
     */
    //Create
    public void CreateCritic(Critic critic)
    {
        _context.Critics.Add(critic);
        _context.SaveChanges();
    }
    //Read
    public Critic ReadCritic(int id)
    {
        var critic = _context.Critics.SingleOrDefault(critic => critic.Id == id);
        return critic;
    }
    public IEnumerable<Critic> ReadAllCritics()
    {
        var critics = _context.Critics.ToList();
        return critics;
    }
    public IEnumerable<Critic> ReadCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth)
    {
        var query = _context.Critics.AsQueryable();
        if (name != null)
        {
            query = query.Where(critic => critic.Name.Contains(name));
        }

        if (dateOfBirth.HasValue)
        {
            query = query.Where(critic => critic.DateOfBirth == dateOfBirth.Value);
        }
        return query.ToList();
    }
    //Sprint 4 Eager Loading
    public IEnumerable<Critic> ReadAllCriticsWithReviewAssignments()
    {
        return _context.Critics
            .Include(critic => critic.ReviewAssignments)
            .ThenInclude(reviewassignment => reviewassignment.Review)
            .ToList();
    }
    //Update
    public void UpdateCritic(Critic critic)
    {
        _context.Critics.Update(critic);
        _context.SaveChanges();
    }
    //Delete
    //not needed
    
    
    /**
     * Review Methods
     */
    //Create
    public void CreateReview(Review review)
    {
        _context.Reviews.Add(review);
        _context.SaveChanges();
    }
    //Read
    public Review ReadReview(int id)
    {
        return _context.Reviews
            .Include(r => r.User)
            .SingleOrDefault(review => review.Id == id);
    }
    public IEnumerable<Review> ReadAllReviews()
    {
        var reviews = _context.Reviews.ToList();
        return reviews;
    }
    public IEnumerable<Review> ReadReviewsByAlbum(int albumId)
    {
        var reviews = _context.Reviews.Where(review => review.Album.Id == albumId).ToList();
        return reviews;
    }
    //Sprint 4 Eager Loading
    public IEnumerable<Review> ReadAllReviewsWithCriticAndAlbum()
    {
        return _context.Reviews
            .Include(review => review.Album)
            .Include(review => review.ReviewAssignments)
            .ThenInclude(reviewassignment => reviewassignment.Critic)
            .ToList();
    }
    public IEnumerable<Review> ReadReviewsOfCritic(int criticId)
    {
        return _context.ReviewAssignments
            .Where(reviewassignment => reviewassignment.CriticId == criticId)
            .Select(reviewassignment => reviewassignment.Review)
            .ToList();
    }
    //Sprint 5
    public Review ReadReviewWithCritics(int id)
    {
        return _context.Reviews
            .Include(r => r.User)
            .Include(a => a.Album)
            .Include(p => p.Publisher)
            .Include(reviewassignment => reviewassignment.ReviewAssignments)
            .ThenInclude(critic => critic.Critic)
            .FirstOrDefault(review => review.Id == id);
    }
    public IEnumerable<Review> ReadAllReviewsWithAlbums()
    {
        return _context.Reviews
            .Include(review => review.Album)
            .ToList();
    }
    //Update
    public void UpdateReview(Review review)
    {
        _context.Reviews.Update(review);
        _context.SaveChanges();
    }
    //Delete
    //not needed
    
    /**
     * Publisher Methods
     */
    //Create
    public void CreatePublisher(Publisher publisher)
    {
        _context.Publishers.Add(publisher);
        _context.SaveChanges();
    }
    //Read
    public Publisher ReadPublisher(int id)
    {
        var publisher = _context.Publishers.SingleOrDefault(publisher => publisher.Id == id);
        return publisher;
    }
    public IEnumerable<Publisher> ReadAllPublishers()
    {
        var publishers = _context.Publishers.ToList();
        return publishers;
    }
    public IEnumerable<Publisher> ReadPublishersByName(string name)
    {
        var publishers = _context.Publishers.Where(publisher => publisher.Name.Contains(name)).ToList();
        return publishers;
    }
    //Update
    public void UpdatePublisher(Publisher publisher)
    {
        _context.Publishers.Update(publisher);
        _context.SaveChanges();
    }
    //Delete
    //not needed
    
    /**
     * Review Assignment Methods
     */
    //Create
    public void CreateReviewAssignment(ReviewAssignment reviewAssignment)
    {
        _context.ReviewAssignments.Add(reviewAssignment);
        _context.SaveChanges();
    }
    //Read
    public ReviewAssignment ReadReviewAssignment(int id)
    {
        var reviewAssignment = _context.ReviewAssignments.SingleOrDefault(ra => ra.Id == id);
        return reviewAssignment;
    }
    public IEnumerable<ReviewAssignment> ReadAllReviewAssignments()
    {
        var reviewAssignments = _context.ReviewAssignments.ToList();
        return reviewAssignments;
    }
    //Update
    //not needed
    
    //Delete
    //RA id meegeven
    public void DeleteReviewAssignment(int reviewId, int criticId)
    {
        var reviewAssignment = _context.ReviewAssignments
            .FirstOrDefault(ra => ra.ReviewId == reviewId && ra.CriticId == criticId);
        if (reviewAssignment == null)
        {
            throw new Exception("This review assignment relation does not exist.");
        }
        _context.ReviewAssignments.Remove(reviewAssignment);
        _context.SaveChanges();
    }
    
    
    //Sprint 7
    public IdentityUser ReadUser(string dataOwner)
    {
        return _context.Users.SingleOrDefault(u => u.UserName == dataOwner);
    }
    
}