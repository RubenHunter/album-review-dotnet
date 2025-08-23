using System.ComponentModel.DataAnnotations;
using ReviewManagement.BL.Domain;
using ReviewManagement.DAL;

namespace ReviewManagement.BL;

public class Manager : IManager
{
     private readonly IRepository _repository;

        public Manager(IRepository repository)
        {
            _repository = repository;
        }

        // Album Methods
        //Add
        public Album AddAlbum(string title, string artist, AlbumType albumType, DateOnly releaseDate, int duration, int numberOfTracks, double firstWeekSales, int? ratingAOTY)
        {
            var album = new Album
            {
                Title = title,
                Artist = artist,
                AlbumType = albumType,
                ReleaseDate = releaseDate,
                Duration = duration,
                NumberOfTracks = numberOfTracks,
                FirstWeekSales = firstWeekSales,
                RatingAOTY = ratingAOTY
            };

            // Validate album
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(album);
            if (!Validator.TryValidateObject(album, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }

            // Add album via repository
            _repository.CreateAlbum(album);

            return album;
          
        }
        //Get
        public Album GetAlbum(int id)
        {
            return _repository.ReadAlbum(id);
        }
        public IEnumerable<Album> GetAllAlbums()
        {
            return _repository.ReadAllAlbums();
        }
        public IEnumerable<Album> GetAlbumsByArtist(string artist)
        {
            return _repository.ReadAlbumsByArtist(artist);
        }
        //Sprint 4 Eager Loading
        public IEnumerable<Album> GetAllAlbumsWithReviews()
        {
            return _repository.ReadAllAlbumsWithReviews();
        }
        //Change
        public void ChangeAlbum(Album album)
        {
            // Validate album
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(album);
            if (!Validator.TryValidateObject(album, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }
            
            _repository.UpdateAlbum(album);
        }
        //Remove
        //not needed
       

        // Critic Methods
        //Add
        public Critic AddCritic(string name, char gender, int age, string country, DateOnly dateOfBirth)
        {
            var critic = new Critic
            {
                Name = name,
                Gender = gender,
                Age = age,
                Country = country,
                DateOfBirth = dateOfBirth
            };
            
            _repository.CreateCritic(critic);
            return critic;
        }
        //Get
        public Critic GetCritic(int id)
        {
            return _repository.ReadCritic(id);
        }
        public IEnumerable<Critic> GetAllCritics()
        {
            return _repository.ReadAllCritics();
        }
        public IEnumerable<Critic> GetCriticsByNameAndDateOfBirth(string name, DateOnly? dateOfBirth)
        {
            return _repository.ReadCriticsByNameAndDateOfBirth(name, dateOfBirth);
        }
        //Sprint 4 Eager Loading
        public IEnumerable<Critic> GetAllCriticsWithReviewAssignments()
        {
            return _repository.ReadAllCriticsWithReviewAssignments();
        }
        //Change
        public void ChangeCritic(Critic critic)
        {
            // Validate critic
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(critic);
            if (!Validator.TryValidateObject(critic, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }
            _repository.UpdateCritic(critic);
        }
        //Remove
        //not needed

        
        // Review Methods
        //Add
        public Review AddReview(int albumId, int publisherId, List<int> criticIds, string title, int? rating, DateOnly publishingDate, string platform, string dataOwner)
        {
            var album = _repository.ReadAlbum(albumId);
            if (album == null)
                throw new ArgumentException($"Album with Id {albumId} does not exist.");

            var publisher = _repository.ReadPublisher(publisherId);
            if (publisher == null)
            {
                throw new ArgumentException($"Publisher with Id {publisherId} does not exist.");
            }
            
            var critics = new List<Critic>();
            foreach (var criticId in criticIds)
            {
                var critic = _repository.ReadCritic(criticId);
                if (critic == null)
                    throw new ArgumentException($"Critic with Id {criticId} does not exist.");
                critics.Add(critic);
            }

            var review = new Review
            {
                PublisherId = publisherId,
                Publisher = publisher,
                AlbumId = albumId,
                Album = album,
                Title = title,
                Rating = rating,
                PublishingDate = publishingDate,
                Platform = platform,
                User = _repository.ReadUser(dataOwner)
            };
            
            // Vergeet je validatie niet!
            Validator.ValidateObject(review, new ValidationContext(review));
            
            _repository.CreateReview(review);
            return review;
        }
        //Get
        public Review GetReview(int id)
        {
            return _repository.ReadReview(id);
        }
        public IEnumerable<Review> GetAllReviews()
        {
            return _repository.ReadAllReviews();
        }
        public IEnumerable<Review> GetReviewsByAlbum(int albumId)
        {
            return _repository.ReadReviewsByAlbum(albumId);
        }
        //Sprint 4 Eager Loading
        public IEnumerable<Review> GetAllReviewsWithCriticAndAlbum()
        {
            return _repository.ReadAllReviewsWithCriticAndAlbum();
        }
        public IEnumerable<Review> GetReviewsOfCritic(int criticId)
        {
            return _repository.ReadReviewsOfCritic(criticId);
        }
        //Sprint 5
        public Review GetReviewWithCritics(int id)
        {
            return _repository.ReadReviewWithCritics(id);
        }
        public IEnumerable<Review> GetAllReviewsWithAlbums()
        {
            return _repository.ReadAllReviewsWithAlbums();
        }
        //Change
        public void ChangeReview(Review review)
        {
            // Validate review
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(review);
            if (!Validator.TryValidateObject(review, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }
            _repository.UpdateReview(review);
        }
        //Remove
        //not needed
        
        //Publisher Methods
        //Add
        public Publisher AddPublisher(string name, decimal marketValue, string ceoName, int yearFounded, string registeredAddress, int numberOfEmployees, string country)
        {
            var publisher = new Publisher
            {
                Name = name,
                MarketValue = marketValue,
                CEOName = ceoName,
                YearFounded = yearFounded,
                RegisteredAddress = registeredAddress,
                NumberOfEmployees = numberOfEmployees,
                Country = country
            };

            // Validate publisher
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(publisher);
            if (!Validator.TryValidateObject(publisher, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }

            _repository.CreatePublisher(publisher);
            return publisher;
        }
        //Get
        public Publisher GetPublisher(int id)
        {
            return _repository.ReadPublisher(id);
        }
        public IEnumerable<Publisher> GetAllPublishers()
        {
            return _repository.ReadAllPublishers();
        }
        public IEnumerable<Publisher> GetPublishersByName(string name)
        {
            return _repository.ReadPublishersByName(name);
        }
        //Change
        public void ChangePublisher(Publisher publisher)
        {
            // Validate publisher
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(publisher);
            if (!Validator.TryValidateObject(publisher, context, validationResults, true))
            {
                throw new ValidationException(validationResults.First().ErrorMessage);
            }
            _repository.UpdatePublisher(publisher);
        }
        //Remove
        //not needed
       
        // ReviewAssignment Methods
        //Add
        public ReviewAssignment AddReviewAssignment(int reviewId, int criticId, string comments)
        {
            var review = _repository.ReadReview(reviewId);
            if (review == null)
                throw new ArgumentException($"Review with Id {reviewId} does not exist.");

            var critic = _repository.ReadCritic(criticId);
            if (critic == null)
                throw new ArgumentException($"Critic with Id {criticId} does not exist.");

            var reviewAssignment = new ReviewAssignment
            {
                Review = review,
                Critic = critic,
                ReviewDate =  DateTime.Now,
                Comments = comments
            };

            _repository.CreateReviewAssignment(reviewAssignment);
            return reviewAssignment;
        }
        //Get
        public ReviewAssignment GetReviewAssignment(int id)
        {
            return _repository.ReadReviewAssignment(id);
        }
        public IEnumerable<ReviewAssignment> GetAllReviewAssignments()
        {
            return _repository.ReadAllReviewAssignments();
        }
        //Change
        //not needed (maybe later for editing comments)
        
        //Remove
        public void RemoveReviewAssignment(int reviewId, int criticId)
        {
            if (reviewId <= 0 || criticId <= 0)
                throw new ArgumentException("ReviewId and CriticId must be greater than zero.");

            _repository.DeleteReviewAssignment(reviewId, criticId);
        }
}