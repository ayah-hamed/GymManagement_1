namespace GymManagement.Entities;

// not a table - part of the member or trainer table
public class Address
{
    // string.Empty => starts with an empty string instead of null
    public string BuildingNumber { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
