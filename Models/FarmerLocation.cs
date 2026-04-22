using Farmers_Market_API.Models.Enums;

namespace Farmers_Market_API.Models;

public struct FarmerLocation
{
    public string FarmName { get; set; }
    public string Town { get; set; }
    public Province Province { get; set; } // Uses your new Province enum

    public FarmerLocation(string farmName, string town, Province province)
    {
        FarmName = farmName;
        Town = town;
        Province = province;
    }
}