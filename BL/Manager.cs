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

        // Critic Methods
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

        // Review Methods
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
        
        //TODO: maak het zodat het de nieuwe review class attributes gebruikt
        public Review AddReview(int albumId, List<int> criticIds, string title, int? rating, DateOnly publishingDate, string platform)
        {
            var album = _repository.ReadAlbum(albumId);
            if (album == null)
                throw new ArgumentException($"Album with Id {albumId} does not exist.");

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
                Album = album,
                Title = title,
                Rating = rating,
                PublishingDate = publishingDate,
                Platform = platform
            };
            
            _repository.CreateReview(review);
            return review;
        }
        
        //TODO: alle CRUD voor reviewAssignment en publisher maken
}