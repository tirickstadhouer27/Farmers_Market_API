using Farmers_Market_API.Models.Enums; // IMPORTANT: Include this

namespace Farmers_Market_API.Models;

public class ProduceListing
{
    public int ListingId { get; set; }
    public int FarmerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    
    // CHANGED: From string to Category enum
    public Category Category { get; set; } 
    
    public double PricePerKg { get; set; }
    public double QuantityKg { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime HarvestDate { get; set; }
    public DateTime DateListed { get; set; }
    public string? Description { get; set; }

    public ProduceListing(int id, int farmerId, string name, Category category, double price, 
                          double qty, bool avail, DateTime harvest, DateTime listed, string? desc)
    {
        ListingId = id;
        FarmerId = farmerId;
        ProductName = name;
        Category = category; // Enum assignment
        PricePerKg = price;
        QuantityKg = qty;
        IsAvailable = avail;
        HarvestDate = harvest;
        DateListed = listed;
        Description = desc;
    }
}