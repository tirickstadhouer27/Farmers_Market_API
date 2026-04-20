namespace Farmers_Market_API.Models;

public class ProduceListing
{
    public int ListingId { get; set; }
    public int FarmerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = "Other";
    public double PricePerKg { get; set; }
    public double QuantityKg { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime HarvestDate { get; set; }
    public DateTime DateListed { get; set; }
    public string Description { get; set; } = string.Empty;

    // Constructor to match your Controller's "new(...)" calls
    public ProduceListing(int id, int farmerId, string name, string category, double price, 
                          double qty, bool avail, DateTime harvest, DateTime listed, string desc)
    {
        ListingId = id;
        FarmerId = farmerId;
        ProductName = name;
        Category = category;
        PricePerKg = price;
        QuantityKg = qty;
        IsAvailable = avail;
        HarvestDate = harvest;
        DateListed = listed;
        Description = desc;
    }

    // Required for JSON deserialization in POST requests
    public ProduceListing() { }

    public string GetFormattedSummary()
    {
        return $"{ProductName} ({Category}) - R{PricePerKg}/kg. Available: {QuantityKg}kg.";
    }

    public double CalculateRevenue()
    {
        return PricePerKg * QuantityKg;
    }
}