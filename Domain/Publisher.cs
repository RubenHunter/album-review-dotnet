using System.ComponentModel.DataAnnotations;

namespace ReviewManagement.BL.Domain;

public class Publisher
{
    //Kan independant publisher(critic) zijn dus Publisher hoeft niet bij een review te staan
    public int Id { get; set; } // Key property

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; }
    public decimal MarketValue { get; set; }
    public string CEOName { get; set; }
    public int YearFounded { get; set; }
    public string RegisteredAddress { get; set; }
    public int NumberOfEmployees { get; set; }
    public string Country { get; set; }


    // Navigation property
    public ICollection<Review> Reviews { get; set; }

    public Publisher()
    {
        Reviews = new List<Review>();
    }
}