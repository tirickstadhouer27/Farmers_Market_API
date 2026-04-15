namespace Farmers_Market_Api.Models;

public class Farmer
{
    public int FarmerId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string FarmName { get; set; }
    public string Location { get; set; }
    public string Province { get; set; }
    public double Rating { get; set; }
    public bool IsVerified { get; set; }

    // Ch. 4: Constructor
    public Farmer(int id, string name, string farm, string location, string province)
    {
        FarmerId = id;
        FullName = name;
        FarmName = farm;
        Location = location;
        Province = province;
        
        // Default values for new farmers
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Rating = 0.0;
        IsVerified = false;
    }

    // Optional: Parameterless constructor (Required by some JSON serializers)
    public Farmer() { } 
}