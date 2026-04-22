using Farmers_Market_API.Models;
using Farmers_Market_API.Models.Enums; // Required for the Enum types
using Microsoft.AspNetCore.Mvc;

namespace Farmers_Market_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProduceController : ControllerBase
{
    private static List<ProduceListing> _listings = new List<ProduceListing>();

    [HttpGet]
    public ActionResult<IEnumerable<ProduceListing>> Get() => Ok(_listings);

    [HttpPost]
    public ActionResult Post([FromBody] ProduceListing newListing)
    {
        _listings.Add(newListing);
        return Ok(new { message = "Listing added", count = _listings.Count });
    }

    [HttpGet("available")]
    public ActionResult<IEnumerable<ProduceListing>> GetAvailable()
    {
        return Ok(_listings.Where(x => x.IsAvailable).ToList());
    }

    // FIXED: Now works with the Category enum
    [HttpGet("category/{category}")]
    public ActionResult<IEnumerable<ProduceListing>> GetByCategory(Category category)
    {
        // Because 'category' is an Enum type, .NET automatically converts 
        // the string from the URL (e.g., "Fruit") into the Enum value (Category.Fruit).
        var filtered = _listings.Where(x => x.Category == category).ToList();
        
        return Ok(filtered);
    }
}