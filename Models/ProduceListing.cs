namespace Farmers_Market_Api.Models;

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
    public DateTime DateListed { get; set; } = DateTime.Now;

    public string GetFormattedSummary()
    {
        return $"{ProductName} ({Category}) - R{PricePerKg}/kg. Available: {QuantityKg}kg.";
    }

    public double CalculateRevenue()
    {
        return PricePerKg * QuantityKg;
    }
}