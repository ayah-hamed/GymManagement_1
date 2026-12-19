namespace GymManagement.Entities;

// entity - represents a scheduled training session
public class Session : BaseEntity<int>
{
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // foreign key => id of the trainer conducting this session
    public int TrainerId { get; set; }
    // navigation property - related trainer; null! suppresses the initial null warning
    public Trainer Trainer { get; set; } = null!;
}
