using System.ComponentModel.DataAnnotations;

namespace ReviewManagement.BL.Domain;

public class Review : IValidatableObject
{
    //Review: int ID, (Album Album), (Critici Critici), String Title, int? Rating, DateOnly PublishingDate, String Platform
    
    public int Id { get; set; }
    
    public Album Album { get; set; }
    
    public ICollection<Critic> Critics { get; set; }
    
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; }
    
    public int? Rating { get; set; } // Nullable
    
    [DataType(DataType.Date)]
    [Display(Name = "Publishing Date")]
    public DateOnly PublishingDate { get; set; }
    
    [Required(ErrorMessage = "Platform is required.")]
    public string Platform { get; set; }

    public Review()
    {
        Critics = new List<Critic>();
    }

    public override string ToString()
    {
        string criticsNames = string.Join(", ", Critics.Select(c => c.Name));
        return $"Review ID: {Id}, Title: {Title}, Rating: {(Rating.HasValue ? Rating.ToString() : "N/A")}, Published on: {PublishingDate:yyyy-MM-dd}, Platform: {Platform}, Critics: {criticsNames}";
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