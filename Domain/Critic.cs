using System.ComponentModel.DataAnnotations;

namespace ReviewManagement.BL.Domain;

public class Critic
{
    //Critic: String Name, Char Gender, int Age, String country, DateOnly DateOfBirth
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; }
    
    [RegularExpression("^[MF]$", ErrorMessage = "Gender must be 'M' or 'F'.")]
    public char Gender { get; set; }
    
    [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
    public int Age { get; set; }
    
    [Required(ErrorMessage = "Country is required.")]
    public string Country { get; set; }
    
    [DataType(DataType.Date)]
    [PastDate(ErrorMessage = "Date of birth should be in the past.")]
    public DateOnly DateOfBirth { get; set; }

    // Relationships
    // Navigation property
    public ICollection<ReviewAssignment> ReviewAssignments { get; set; }

    public Critic()
    {
        ReviewAssignments = new List<ReviewAssignment>();
    }


    public override string ToString()
    {
        return $"{Name} (Gender: {Gender}, Age: {Age}, Country: {Country}, Born: {DateOfBirth:yyyy-MM-dd})";
    }
}