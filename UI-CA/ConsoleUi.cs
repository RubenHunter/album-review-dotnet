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
            Console.Write("Choice (0-6): ");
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


}
