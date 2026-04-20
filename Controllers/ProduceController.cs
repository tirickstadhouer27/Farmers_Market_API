using Farmers_Market_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Farmers_Market_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProduceController : ControllerBase
{
    private static List<ProduceListing> ProduceListings =
    [
       new(4, 1, "Spinach", "Vegetable", 12.0, 30, true, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1), "Freshly picked baby spinach."),
    new(5, 2, "Apples", "Fruit", 15.0, 100, true, DateTime.Now.AddDays(-3), DateTime.Now.AddDays(-1), "Crisp Gala apples."),
    new(6, 3, "Maize", "Grain", 8.5, 500, true, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-5), "Dry white maize."),
    new(7, 1, "Milk", "Dairy", 22.0, 40, true, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(0), "Fresh raw cow's milk."),
    new(8, 2, "Potatoes", "Vegetable", 7.0, 300, true, DateTime.Now.AddDays(-7), DateTime.Now.AddDays(-4), "Large washed potatoes."),
    new(9, 3, "Blueberries", "Fruit", 45.0, 10, true, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(0), "Organic blueberries."),
    new(10, 1, "Wheat", "Grain", 10.0, 800, true, DateTime.Now.AddDays(-15), DateTime.Now.AddDays(-10), "Harvested winter wheat."),
    new(11, 2, "Yogurt", "Dairy", 30.0, 20, true, DateTime.Now.AddDays(0), DateTime.Now.AddDays(0), "Homemade plain yogurt."),
    new(12, 3, "Onions", "Vegetable", 6.5, 150, true, DateTime.Now.AddDays(-3), DateTime.Now.AddDays(-2), "Red onions."),
    new(13, 1, "Pears", "Fruit", 18.0, 60, true, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1), "Sweet Packham pears.")
    ];

    [HttpGet]
    public IActionResult GetProduceListings() => Ok(ProduceListings);

    [HttpGet("{id}")]
    public IActionResult GetProduceListingById(int id)
    {
        var produce = ProduceListings.FirstOrDefault(p => p.ListingId == id);
        return produce == null ? NotFound() : Ok(produce);
    }

    [HttpGet("{id}/summary")]
    public IActionResult GetProduceListingSummary(int id)
    {
        var produce = ProduceListings.FirstOrDefault(p => p.ListingId == id);
        return produce == null ? NotFound() : Ok(produce.GetFormattedSummary());
    }

    [HttpPost]
    public IActionResult CreateProduceListing([FromBody] ProduceListing newListing)
    {
        ProduceListings.Add(newListing);
        return Ok(ProduceListings); 
    }

    
    [HttpGet("available")]
    public IActionResult GetAvailableProduce()
    {
        List<ProduceListing> availableProduce = new List<ProduceListing>();
        
        for (int i = 0; i < ProduceListings.Count; i++)
        {
            // Ensure this property matches your model (e.g., IsAvailable vs isAvailable)
            if (ProduceListings[i].IsAvailable)
            {
                availableProduce.Add(ProduceListings[i]);
            }
        }
        
        return Ok(availableProduce);
    }


    [HttpGet("catergory/{catergory}")]
    public IActionResult GetProduceByCategory([FromRoute] string category)
    {
        return Ok(ProduceListings.Where(produce => produce.Category == category).ToList());
    }
        
}