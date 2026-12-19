using GymManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities
{
public class Trainer : GymUser
{

        // CreatedAt --> JoinDate
        //public DateTime HireDate { get; set; }
    public string Speciality { get; set; } = string.Empty;
    // navigation collection - one trainer can conduct many sessions
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
}

