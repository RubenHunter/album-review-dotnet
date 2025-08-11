namespace ReviewManagement.BL.Domain;

public class ReviewAssignment
{
    public int Id { get; set; } // Key property

    public int ReviewId { get; set; }
    public Review Review { get; set; }

    public int CriticId { get; set; }
    public Critic Critic { get; set; }

    // Additional properties
    public DateTime ReviewDate { get; set; }
    public string Comments { get; set; }
}