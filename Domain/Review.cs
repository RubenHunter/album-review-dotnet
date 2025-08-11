using System.ComponentModel.DataAnnotations;

namespace ReviewManagement.BL.Domain;

public class Review : IValidatableObject
{
    //Review: int ID, (Album Album), (Critici Critici), String Title, int? Rating, DateOnly PublishingDate, String Platform
    /*
     not yet
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    */
    
    public int Id { get; set; }
    
    // Foreign keys
    public int PublisherId { get; set; } // Scalar property (foreign key)
    public Publisher Publisher { get; set; } // Navigation property
    
    public int AlbumId { get; set; } // Scalar property (foreign key)
    public Album Album { get; set; } // Navigation property
    
    
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } // Scalar property
    
    public int? Rating { get; set; } // Scalar property (nullable)
    
    [DataType(DataType.Date)]
    [Display(Name = "Publishing Date")]
    public DateOnly PublishingDate { get; set; } // Scalar property
    
    [Required(ErrorMessage = "Platform is required.")]
    public string Platform { get; set; } // Scalar property
    
    /*
     for later
     // Link to the ASP.NET Identity user
    public string UserId { get; set; }
    public User User { get; set; }
     */
    
    // Navigation property
    public ICollection<ReviewAssignment> ReviewAssignments { get; set; }

    
    public Review()
    {
        ReviewAssignments = new List<ReviewAssignment>();
    }

    public override string ToString()
    {
        string criticsNames = string.Join(", ", ReviewAssignments.Select(ra => ra.Critic.Name));
        return
            $"Review ID: {Id}, Title: {Title}, Rating: {(Rating.HasValue ? Rating.ToString() : "N/A")}, Published on: {PublishingDate:yyyy-MM-dd}, Platform: {Platform}, Critics: {criticsNames}";
    }
    
    // Custom Validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PublishingDate > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Publishing Date cannot be in the future.", new[] { nameof(PublishingDate) });
        }

        if (Rating.HasValue && (Rating < 1 || Rating > 10))
        {
            yield return new ValidationResult("Rating must be between 1 and 10.", new[] { nameof(Rating) });
        }
    }
}