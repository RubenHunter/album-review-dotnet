using System.ComponentModel.DataAnnotations;
using ReviewManagement.BL;
using ReviewManagement.BL.Domain;
//using ReviewManagement.UI.CA.Extentions;

namespace ReviewManagement.UI.CA;


public class ConsoleUi
{
        private readonly IManager _manager;

        public ConsoleUi(IManager manager)
        {
            _manager = manager;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                DisplayMenu();
                
                bool validInput = int.TryParse(Console.ReadLine(), out int input);
                
                if (!validInput)
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (input)
                {
                    case 0:
                        running = false;
                        break;
                    case 1:
                        ShowAllAlbums();
                        break;
                    case 2:
                        ShowAlbumsByArtist();
                        break;
                    case 3:
                        ShowAllCritics();
                        break;
                    case 4:
                        ShowCriticsByCriteria();
                        break;
                    case 5:
                        AddAlbum();
                        break;
                    case 6:
                        AddCritic();
                        break;
                    case 7 :
                        AddReviewToCritic();
                        break;
                    case 8:
                        RemoveReviewFromCritic();
                        break;
                    case 9:
                        ShowAllAlbumsWithReviews();
                        break;
                    case 10:
                        ShowAllCriticsWithReviewAssignments();
                        break;
                    case 11:
                        ShowAllReviewsWithCriticAndAlbum();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please select a number between 0 and 6.");
                        break;
                }
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("==========================");
            Console.WriteLine("0) Quit");
            Console.WriteLine("1) Show all albums");
            Console.WriteLine("2) Show albums by artist");
            Console.WriteLine("3) Show all critics");
            Console.WriteLine("4) Show critics by name and/or date of birth");
            Console.WriteLine("5) Add an album");
            Console.WriteLine("6) Add a critic");
            Console.WriteLine("7) Add review to critic");
            Console.WriteLine("8) Remove review from critic");
            Console.WriteLine("9) Show all albums with reviews");
            Console.WriteLine("10) Show all critics with review assignments");
            Console.WriteLine("11) Show all reviews with critic and album");
            Console.Write("Choice (0-11): ");
        }

        private void ShowAllAlbums()
        {
            Console.WriteLine("All Albums");
            Console.WriteLine("==========");
            foreach (var album in _manager.GetAllAlbums())
            {
                Console.WriteLine(album);
            }
        }

        private void ShowAlbumsByArtist()
        {
            Console.Write("Enter artist name to filter albums: ");
            string artist = Console.ReadLine();
            var albums = _manager.GetAlbumsByArtist(artist);

            Console.WriteLine($"\nAlbums by {artist}:");
            if (albums.Any())
            {
                foreach (var album in albums)
                {
                    Console.WriteLine(album);
                }
            }
            else
            {
                Console.WriteLine("No albums found for this artist.");
            }
        }

        private void ShowAllCritics()
        {
            Console.WriteLine("All Critics");
            Console.WriteLine("===========");
            foreach (var critic in _manager.GetAllCritics())
            {
                Console.WriteLine(critic);
            }
        }

        private void ShowCriticsByCriteria()
        {
            Console.Write("Enter (part of) a name or leave blank: ");
            string nameInput = Console.ReadLine()?.Trim();

            Console.Write("Enter a full date of birth (yyyy-mm-dd) or leave blank: ");
            string dateInput = Console.ReadLine()?.Trim();

            DateOnly? date = null;
            if (DateOnly.TryParse(dateInput, out DateOnly parsedDate))
            {
                date = parsedDate;
            }

            var critics = _manager.GetCriticsByNameAndDateOfBirth(nameInput, date);

            Console.WriteLine("\nFiltered Critics:");
            if (critics.Any())
            {
                 foreach (var critic in critics)
                 {
                     Console.WriteLine(critic);
                 }
            }else
            {
                Console.WriteLine("No critics found matching the criteria.");
            }
           
        }

        private void AddAlbum()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Add Album");
                    Console.WriteLine("=========");
                    
                    Console.Write("Title: ");
                    string title = Console.ReadLine();

                    Console.Write("Artist: ");
                    string artist = Console.ReadLine();

                    Console.WriteLine("Album Type:");
                    foreach (var type in Enum.GetValues<AlbumType>())
                    {
                        Console.WriteLine($"{(int)type}) {type}");
                    }

                    Console.Write("Select Album Type number: ");
                    string typeInput = Console.ReadLine();
                    AlbumType albumType = (AlbumType)Enum.Parse(typeof(AlbumType), typeInput);

                    Console.Write("Release Date (yyyy-mm-dd): ");
                    DateOnly releaseDate = DateOnly.Parse(Console.ReadLine());

                    Console.Write("Duration (in minutes): ");
                    int duration = int.Parse(Console.ReadLine());

                    Console.Write("Number of Tracks: ");
                    int numberOfTracks = int.Parse(Console.ReadLine());

                    Console.Write("First Week Sales (optional): ");
                    string salesInput = Console.ReadLine();
                    double firstWeekSales = string.IsNullOrWhiteSpace(salesInput) ? 0 : double.Parse(salesInput);

                    Console.Write("Rating AOTY (optional): ");
                    string ratingInput = Console.ReadLine();
                    int? ratingAOTY = string.IsNullOrWhiteSpace(ratingInput) ? (int?)null : int.Parse(ratingInput);

                    // Attempt to add the album using the manager's AddAlbum method
                    var album = _manager.AddAlbum(title, artist, albumType, releaseDate, duration, numberOfTracks,
                        firstWeekSales, ratingAOTY);

                    // If successful, display success message and break out of loop
                    Console.WriteLine($"Album '{album.Title}' added successfully with ID {album.Id}.");
                    break;
                }
                catch (ValidationException ex)
                {
                    // Catch validation errors, display them, and restart the loop
                    Console.WriteLine($"Validation Error: {ex.Message}");
                    Console.WriteLine("Please try again...");
                }
                catch (Exception ex)
                {
                    // Catch any other general errors
                    Console.WriteLine($"Error: {ex.Message}");
                    break; 
                }
            }
        }



        private void AddCritic()
        {
            Console.WriteLine("\nAdd Critic");
            Console.WriteLine("===========");

            string name;
            Console.Write("Name: ");
            name = Console.ReadLine();

            char gender;
            Console.Write("Gender (M/F): ");
            string genderInput = Console.ReadLine()?.ToUpper();
            if (genderInput.Length >= 1)
            {
                gender = genderInput[0]; 
            }
            else
            {
                gender = ' ';
            }
            
            Console.Write("Age: ");
            int.TryParse(Console.ReadLine(), out int age);

            Console.Write("Country: ");
            string country = Console.ReadLine();

            Console.Write("Date of birth (yyyy-mm-dd): ");
            DateOnly.TryParse(Console.ReadLine(), out DateOnly dateOfBirth);

            var critic = new Critic
            {
                Name = name,
                Gender = gender,
                Age = age,
                Country = country,
                DateOfBirth = dateOfBirth
            };

            // Trigger validation
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(critic);
            //use of TryValidateObject since Album.cs is the IValidatableObject and only 1 was allowed.
            if (!Validator.TryValidateObject(critic, validationContext, validationResults, true))
            {
                foreach (var validationResult in validationResults)
                {
                    Console.WriteLine($"\nError: {validationResult.ErrorMessage}");
                }
                Console.WriteLine("Please try adding the critic again...");
                AddCritic(); 
            }
            else
            {
                try
                {
                    var addedCritic = _manager.AddCritic(name, gender, age, country, dateOfBirth);
                    Console.WriteLine($"Critic '{addedCritic.Name}' added successfully with ID {addedCritic.Id}.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void ShowAllAlbumsWithReviews()
        {
            Console.WriteLine("All Albums with Reviews");
            Console.WriteLine("========================");
            foreach (var album in _manager.GetAllAlbumsWithReviews())
            {
                Console.WriteLine(album);
                if (album.Reviews.Any())
                {
                    foreach (var review in album.Reviews)
                    {
                        Console.WriteLine($"  - {review}");
                    }
                }
                else
                {
                    Console.WriteLine("  No reviews available for this album.");
                }
            }
        }
        
        private void ShowAllCriticsWithReviewAssignments()
        {
            Console.WriteLine("All Critics with Review Assignments");
            Console.WriteLine("===================================");
            foreach (var critic in _manager.GetAllCriticsWithReviewAssignments())
            {
                Console.WriteLine(critic);
                if (critic.ReviewAssignments.Any())
                {
                    foreach (var reviewAssignment in critic.ReviewAssignments)
                    {
                        Console.WriteLine($"  Review: {reviewAssignment.Review.Title} - {reviewAssignment.Comments}");
                    }
                }
                else
                {
                    Console.WriteLine("  No review assignments available for this critic.");
                }
            }
        }
        
        private void ShowAllReviewsWithCriticAndAlbum()
        {
            Console.WriteLine("All Reviews with Critic and Album");
            Console.WriteLine("==================================");
            foreach (var review in _manager.GetAllReviewsWithCriticAndAlbum())
            {
                Console.WriteLine($"Review: {review.Title} - {review.Rating}");
                Console.WriteLine($"  Album: {review.Album.Title} by {review.Album.Artist}");
                foreach (var reviewAssignment in review.ReviewAssignments)
                {
                    Console.WriteLine($"  Critic: {reviewAssignment.Critic.Name} - {reviewAssignment.Comments}");
                }
            }
        }
        
        private void AddReviewToCritic()
        {
            Console.WriteLine("Add Review to Critic");
            Console.WriteLine("=====================");
            
            Console.WriteLine("Which critic would you like to add a review to?");
            var critics = _manager.GetAllCritics();
            foreach (var critic in critics)
            {
                Console.WriteLine($"[{critic.Id}] {critic.Name}");
            }
            Console.Write("Please enter a critic ID: ");
            if (!int.TryParse(Console.ReadLine(), out int criticId))
            {
                Console.WriteLine("Invalid Engine ID. Please enter a valid number.");
                return;
            }
            var critic2 = critics.FirstOrDefault(c => c.Id == criticId);
            if (critic2 == null)
            {
                Console.WriteLine($"No critic found with ID {criticId}. Please try again.");
                return;
            }
            
            Console.WriteLine("Which review would you like to assign to this critic?");
            var reviews = _manager.GetAllReviews();
            foreach (var review in reviews)
            {
                Console.WriteLine($"[{review.Id}] {review.Title}");
            }
            Console.Write("Please enter a review ID: ");
            if (!int.TryParse(Console.ReadLine(), out int reviewId))
            {
                Console.WriteLine("Invalid Review ID. Please enter a valid number.");
                return;
            }
            var review2 = reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review2 == null)
            {
                Console.WriteLine($"No review found with ID {reviewId}. Please try again.");
                return;
            }
            Console.Write("(optional) Enter comments for the review assignment: ");
            string comments = Console.ReadLine();
            
            try
            {
                _manager.AddReviewAssignment(reviewId, criticId, comments);
                Console.WriteLine($"Review '{review2.Title}' has been successfully assigned to Critic '{critic2.Name}'.");
                Console.WriteLine(' ');
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning review: {ex.Message}");
            }
        }
        
        private void RemoveReviewFromCritic()
        {
            Console.WriteLine("Remove Review from Critic");
            Console.WriteLine("==========================");

            Console.WriteLine("Which critic would you like to remove a review from?");
            
            var critics = _manager.GetAllCritics();
            foreach (var critic in critics)
            {
                Console.WriteLine($"[{critic.Id}] {critic.Name}");
            }
            Console.Write("Please enter a critic ID: ");
            if (!int.TryParse(Console.ReadLine(), out int criticId))
            {
                Console.WriteLine("Invalid Engine ID. Please enter a valid number.");
                return;
            }
            var critic2 = critics.FirstOrDefault(c => c.Id == criticId);
            if (critic2 == null)
            {
                Console.WriteLine($"No critic found with ID {criticId}. Please try again.");
                return;
            }
            
            var reviews = _manager.GetReviewsOfCritic(criticId);
            if (!reviews.Any())
            {
                Console.WriteLine($"No reviews found for Critic with ID {criticId}. Please try again.");
                return;
            }
            Console.WriteLine($"Reviews for Critic {critic2.Name}:");
            foreach (var review in reviews)
            {
                Console.WriteLine($"[{review.Id}] {review.Title}");
            }
            Console.WriteLine("Which review would you like to remove from this critic?");
            Console.WriteLine("Please enter a review ID: ");
            if (!int.TryParse(Console.ReadLine(), out int reviewId))
            {
                Console.WriteLine("Invalid review ID. Please enter a valid number.");
                return;
            }
            var review2 = reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review2 == null)
            {
                Console.WriteLine($"No review found with ID {reviewId} for Critic {critic2.Name}. Please try again.");
                return;
            }
            
            try
            {
                _manager.RemoveReviewAssignment(reviewId, criticId);
                Console.WriteLine($"Review with ID {reviewId} removed from Critic with ID {criticId}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing review: {ex.Message}");
            }
        }
        

}
