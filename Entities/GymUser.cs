using GymManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities
{
    public class GymUser : BaseEntity <int>
    {
        public string Name { get; set; } = string.Empty;

        // validation attribute - checks email format when model validation runs
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // regex - accepts egyptian mobile prefixes followed by eight digits
        [RegularExpression(@"^(010|011|012|015)[0-9]{8}$")]
        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }


        // enum => restricts gender to the values defined in Gender.cs
        public Gender Gender { get; set; }
        // creates a nested address instead of three separate member properties
        public Address Address { get; set; } = new Address();
    }
}