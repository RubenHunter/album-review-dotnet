using System.ComponentModel.DataAnnotations;

namespace ReviewManagement.BL.Domain;

public class Album: IValidatableObject
{
    //Album: String Title, String Artist, ENUM AlbumType, DateOnly ReleaseDate, int Duration, int NumberOfTracks, Double FirstWeekSales, int? RatingAOTY.
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Artist is required.")]
    public string Artist { get; set; }
    
    public AlbumType AlbumType { get; set; }
    
    [DataType(DataType.Date)]
    [Display(Name = "Release Date")]
    public DateOnly ReleaseDate { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive integer.")]
    public int Duration { get; set; } // in minutes
    
    [Range(1, int.MaxValue, ErrorMessage = "Number of tracks must be a positive integer.")]
    public int NumberOfTracks { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "First Week Sales must be non-negative.")]
    public double FirstWeekSales { get; set; }
    public int? RatingAOTY { get; set; } // Nullable

    // Relationships
    public ICollection<Review> Reviews { get; set; }

    public Album()
    {
        Reviews = new List<Review>();
    }

    public override string ToString()
    {
        return $"{Title} by {Artist} [{AlbumType}] - Released on {ReleaseDate:yyyy-MM-dd}, Duration: {Duration} mins, Tracks: {NumberOfTracks}, First Week Sales: {FirstWeekSales}k, Rating AOTY: {(RatingAOTY.HasValue ? RatingAOTY.ToString() : "N/A")}";
    }
    
    // Implement IValidatableObject for custom validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReleaseDate > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Release Date cannot be in the future.", new[] { nameof(ReleaseDate) });
        }

        if (FirstWeekSales < 0)
        {
            yield return new ValidationResult("First Week Sales cannot be negative.", new[] { nameof(FirstWeekSales) });
        }

        if (RatingAOTY.HasValue && (RatingAOTY < 1 || RatingAOTY > 10))
        {
            yield return new ValidationResult("Rating AOTY must be between 1 and 10.", new[] { nameof(RatingAOTY) });
        }
    }
}