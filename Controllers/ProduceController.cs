using Farmers_Market_Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Farmers_Market_Api.Controllers;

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

    [HttpGet("category/{category}")]
    public ActionResult<IEnumerable<ProduceListing>> GetByCategory(string category)
    {
        switch (category.ToLower())
        {
            case "fruit":
            case "vegetables":
            case "grain":
                return Ok(_listings.Where(x => x.Category.ToLower() == category.ToLower()).ToList());
            default:
                return BadRequest("Invalid category.");
        }
    }
}