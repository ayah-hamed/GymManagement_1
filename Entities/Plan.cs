namespace GymManagement.Entities;

public class Plan : BaseEntity<int>
{
   
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }

    // boolean flag - true means this plan is available
    public bool IsActive { get; set; } = true;
    

    // navigation collection - a plan can be linked to many memberships
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
 