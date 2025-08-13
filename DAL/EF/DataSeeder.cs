using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL.EF;

public class DataSeeder
{
    public static void Seed(ReviewManagementDbContext context /* misschien dit niet eens nodig, UserManager<User> userManager, RoleManager<IdentityRole> roleManager*/)
    {
        if (!context.Albums.Any())
        {
            // Check if the database is empty to avoid seeding the same data multiple times
            if (!context.Albums.Any() && !context.Reviews.Any() && !context.Critics.Any() &&
                !context.Publishers.Any() &&
                !context.ReviewAssignments.Any())
            {
                /*
                var user1 = motorManagementDbContext.Users.Where(u => u.UserName == "user1@kdg.be").SingleOrDefault();
                var user2 = motorManagementDbContext.Users.Where(u => u.UserName == "user2@kdg.be").SingleOrDefault();
                var user3 = motorManagementDbContext.Users.Where(u => u.UserName == "user3@kdg.be").SingleOrDefault();
                var user4 = motorManagementDbContext.Users.Where(u => u.UserName == "user4@kdg.be").SingleOrDefault();
                var user5 = motorManagementDbContext.Users.Where(u => u.UserName == "user5@kdg.be").SingleOrDefault();
                */
                
                // Create sample data for Albums
                var album1 = new Album
                {
                    Title = "The Dark Side of the Moon",
                    Artist = "Pink Floyd",
                    AlbumType = AlbumType.Studio,
                    ReleaseDate = new DateOnly(1973, 3, 1),
                    Duration = 43,
                    NumberOfTracks = 10,
                    FirstWeekSales = 500000,
                    RatingAOTY = 10
                };
                var album2 = new Album
                {
                    Title = "Abbey Road",
                    Artist = "The Beatles",
                    AlbumType = AlbumType.Studio,
                    ReleaseDate = new DateOnly(1969, 9, 26),
                    Duration = 47,
                    NumberOfTracks = 17,
                    FirstWeekSales = 600000,
                    RatingAOTY = 9
                };
                var album3 = new Album
                {
                    Title = "Thriller",
                    Artist = "Michael Jackson",
                    AlbumType = AlbumType.LP,
                    ReleaseDate = new DateOnly(1982, 11, 30),
                    Duration = 42,
                    NumberOfTracks = 9,
                    FirstWeekSales = 700000,
                    RatingAOTY = 10
                };
                var album4 = new Album
                {
                    Title = "Back in Black",
                    Artist = "AC/DC",
                    AlbumType = AlbumType.Compilation,
                    ReleaseDate = new DateOnly(1980, 7, 25),
                    Duration = 42,
                    NumberOfTracks = 10,
                    FirstWeekSales = 500000,
                    RatingAOTY = 9
                };

                // Create sample Critics
                var critic1 = new Critic
                {
                    Name = "John Doe",
                    Gender = 'M',
                    Age = 45,
                    Country = "USA",
                    DateOfBirth = new DateOnly(1978, 5, 15)
                };
                var critic2 = new Critic
                {
                    Name = "Jane Smith",
                    Gender = 'F',
                    Age = 38,
                    Country = "UK",
                    DateOfBirth = new DateOnly(1985, 8, 22)
                };
                var critic3 = new Critic
                {
                    Name = "Robert Johnson",
                    Gender = 'M',
                    Age = 50,
                    Country = "Canada",
                    DateOfBirth = new DateOnly(1973, 2, 10)
                };
                var critic4 = new Critic
                {
                    Name = "Emily Davis",
                    Gender = 'F',
                    Age = 32,
                    Country = "Australia",
                    DateOfBirth = new DateOnly(1991, 11, 5)
                };

                // Create sample Publishers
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

                // Create sample Reviews
                var review1 = new Review
                {
                    Album = album1,
                    Publisher = publisher1,
                    Title = "A Timeless Classic",
                    Rating = 10,
                    PublishingDate = new DateOnly(1973, 4, 1),
                    Platform = "Print",
                    //UserId = users[0].Id
                };
                var review2 = new Review
                {
                    Album = album2,
                    Publisher = publisher2,
                    Title = "A Masterpiece",
                    Rating = 9,
                    PublishingDate = new DateOnly(1969, 10, 1),
                    Platform = "Print",
                    //UserId = users[2].Id
                };
                var review3 = new Review
                {
                    Album = album3,
                    Publisher = publisher3,
                    Title = "The Best Selling Album of All Time",
                    Rating = 10,
                    PublishingDate = new DateOnly(1982, 12, 1),
                    Platform = "Print",
                    //UserId = users[5].Id
                };
                var review4 = new Review
                {
                    Album = album4,
                    Publisher = publisher4,
                    Title = "Rock and Roll at its Finest",
                    Rating = 9,
                    PublishingDate = new DateOnly(1980, 8, 1),
                    Platform = "Print",
                    //UserId = users[4].Id
                };

                // Additional Reviews
                var review5 = new Review
                {
                    Album = album1,
                    Publisher = publisher2,
                    Title = "A Great Album",
                    Rating = 8,
                    PublishingDate = new DateOnly(1973, 5, 1),
                    Platform = "Online",
                    //UserId = users[4].Id
                };
                var review6 = new Review
                {
                    Album = album2,
                    Publisher = publisher3,
                    Title = "A Wonderful Experience",
                    Rating = 9,
                    PublishingDate = new DateOnly(1969, 11, 1),
                    Platform = "Online",
                    //UserId = users[1].Id
                };
                var review7 = new Review
                {
                    Album = album3,
                    Publisher = publisher4,
                    Title = "A Must Listen",
                    Rating = 10,
                    PublishingDate = new DateOnly(1982, 1, 1),
                    Platform = "Online",
                    //UserId = users[1].Id
                };
                var review8 = new Review
                {
                    Album = album4,
                    Publisher = publisher5,
                    Title = "An Iconic Album",
                    Rating = 9,
                    PublishingDate = new DateOnly(1980, 9, 1),
                    Platform = "Online",
                    //UserId = users[1].Id
                };
                var review9 = new Review
                {
                    Album = album1,
                    Publisher = publisher1,
                    Title = "A Timeless Piece",
                    Rating = 10,
                    PublishingDate = new DateOnly(1973, 6, 1),
                    Platform = "Print",
                    //UserId = users[2].Id
                };
                var review10 = new Review
                {
                    Album = album2,
                    Publisher = publisher2,
                    Title = "A Classic",
                    Rating = 9,
                    PublishingDate = new DateOnly(1969, 12, 1),
                    Platform = "Print",
                    //UserId = users[0].Id
                };
                var review11 = new Review
                {
                    Album = album3,
                    Publisher = publisher3,
                    Title = "A Masterpiece",
                    Rating = 10,
                    PublishingDate = new DateOnly(1982, 2, 1),
                    Platform = "Print",
                    //UserId = users[3].Id
                };

                // Create sample ReviewAssignments
                var reviewAssignment1 = new ReviewAssignment
                    { Id = 1, Review = review1, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Outstanding" };
                var reviewAssignment2 = new ReviewAssignment
                    { Id = 2, Review = review2, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Excellent" };
                var reviewAssignment3 = new ReviewAssignment
                    { Id = 3, Review = review3, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Phenomenal" };
                var reviewAssignment4 = new ReviewAssignment
                    { Id = 4, Review = review4, Critic = critic4, ReviewDate = DateTime.Now, Comments = "Superb" };
                var reviewAssignment5 = new ReviewAssignment
                    { Id = 5, Review = review1, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Amazing" };
                var reviewAssignment6 = new ReviewAssignment
                    { Id = 6, Review = review1, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Fantastic" };
                var reviewAssignment7 = new ReviewAssignment
                    { Id = 7, Review = review2, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Great" };
                var reviewAssignment8 = new ReviewAssignment
                    { Id = 8, Review = review2, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Very Good" };
                var reviewAssignment9 = new ReviewAssignment
                    { Id = 9, Review = review3, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Incredible" };
                var reviewAssignment10 = new ReviewAssignment
                    { Id = 10, Review = review3, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Marvelous" };
                var reviewAssignment11 = new ReviewAssignment
                    { Id = 11, Review = review4, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Excellent" };
                var reviewAssignment12 = new ReviewAssignment
                    { Id = 12, Review = review4, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Outstanding" };
                var reviewAssignment13 = new ReviewAssignment
                    { Id = 13, Review = review1, Critic = critic4, ReviewDate = DateTime.Now, Comments = "Superb" };
                var reviewAssignment14 = new ReviewAssignment
                    { Id = 14, Review = review2, Critic = critic4, ReviewDate = DateTime.Now, Comments = "Fantastic" };
                var reviewAssignment15 = new ReviewAssignment
                    { Id = 15, Review = review5, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Great" };
                var reviewAssignment16 = new ReviewAssignment
                    { Id = 16, Review = review6, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Excellent" };
                var reviewAssignment17 = new ReviewAssignment
                    { Id = 17, Review = review7, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Phenomenal" };
                var reviewAssignment18 = new ReviewAssignment
                    { Id = 18, Review = review8, Critic = critic4, ReviewDate = DateTime.Now, Comments = "Superb" };
                var reviewAssignment19 = new ReviewAssignment
                    { Id = 19, Review = review9, Critic = critic1, ReviewDate = DateTime.Now, Comments = "Outstanding" };
                var reviewAssignment20 = new ReviewAssignment
                    { Id = 20, Review = review10, Critic = critic2, ReviewDate = DateTime.Now, Comments = "Excellent" };
                var reviewAssignment21 = new ReviewAssignment
                    { Id = 21, Review = review11, Critic = critic3, ReviewDate = DateTime.Now, Comments = "Phenomenal" };

                // Add objects to DbSets
                context.Albums.AddRange(album1, album2, album3, album4);
                context.Critics.AddRange(critic1, critic2, critic3, critic4);
                context.Publishers.AddRange(publisher1, publisher2, publisher3, publisher4, publisher5);
                context.Reviews.AddRange(review1, review2, review3, review4, review5, review6, review7, review8, review9, review10, review11);
                context.ReviewAssignments.AddRange(reviewAssignment1, reviewAssignment2, reviewAssignment3,
                    reviewAssignment4, reviewAssignment5, reviewAssignment6, reviewAssignment7, reviewAssignment8, reviewAssignment9, reviewAssignment10, reviewAssignment11, reviewAssignment12, reviewAssignment13, reviewAssignment14, reviewAssignment15, reviewAssignment16, reviewAssignment17, reviewAssignment18, reviewAssignment19, reviewAssignment20, reviewAssignment21);

                /*
                var reviews = context.Reviews.ToList();
                var random = new Random();
                foreach (var review in reviews)
                {
                    var randomUser = userIds[random.Next(userIds.Count)];
                    review.UserId = randomUser;
                }
                */
                // Save changes to the database
                context.SaveChanges();

                // Clear the ChangeTracker to prevent tracking these added objects
                context.ChangeTracker.Clear();
            }
        }else
        {
            Console.WriteLine("Database already seeded.");
        }
    }
}