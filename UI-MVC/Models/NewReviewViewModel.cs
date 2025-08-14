using System.Collections;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ReviewManagement.UI.MVC.Models;

public class NewReviewViewModel : IValidatableObject
{
    
    [Required]
    public int AlbumId { get; set; }
    [Required]
    public int PublisherId { get; set; }
    
    public List<int> CriticIds { get; set; } = new List<int>();
    
    
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100)]
    public string Title { get; set; } 
    
    [Range(1, 10)]
    public int? Rating { get; set; }
    
    /*
    [DataType(DataType.Date)]
    [Display(Name = "Publishing Date")]
    public DateOnly PublishingDate { get; set; }
    */
    
    [Required(ErrorMessage = "Platform is required.")]
    [StringLength(50)]
    public string Platform { get; set; }
    
    //not sure about this one yet public string UserId { get; set; }
    
    public IEnumerable<SelectListItem> Albums { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Critics { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Rating.HasValue && (Rating < 1 || Rating > 10))
        {
            yield return new ValidationResult("Rating must be between 1 and 10.", new[] { nameof(Rating) });
        }
    }
}