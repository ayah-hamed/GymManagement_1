using GymManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities
{
public class Member : GymUser
{
 
        // removed it, will take the joindate as created at
        // will change the name to JoinDate
        // CreatedAt --> JoinDate
    //public DateTime JoinDate { get; set; }

    // nullable string => photo can be missing
    public string? Photo { get; set; }
    // navigation collection - one member can have many memberships, new list starts empty
    public ICollection<Membership> Memberships { get; set; }
        = new List<Membership>();
}

}