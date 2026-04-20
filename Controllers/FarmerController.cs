using Farmers_Market_Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq; // Added for FirstOrDefault

namespace Farmers_Market_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmerController : ControllerBase
{
    private static readonly List<Farmer> farmers = new List<Farmer> 
    { 
        new Farmer(1, "Ibuk", "Ibuk Farms", "Bloemfontein", "Free State"),
        new Farmer(2, "Zeem", "Zeem Garden", "Cape Town", "Western Cape"),
        new Farmer(3, "Deem", "Deem Poultry", "Johannesburg", "Gauteng")
    };

    // GET: api/Farmer
    [HttpGet]
    public ActionResult<List<Farmer>> GetListOfFarmers()
    {
        return Ok(farmers);
    }

    // POST: api/Farmer
    [HttpPost]
    public ActionResult<List<Farmer>> CreateFarmer([FromBody] Farmer newFarmer)
    {
        farmers.Add(newFarmer);
        return Ok(farmers);
    }

    // DELETE: api/Farmer?name=Ibuk
    [HttpDelete]
    public ActionResult<List<Farmer>> Delete([FromQuery] string name)
    {
        var farmer = farmers.FirstOrDefault(f => f.FullName.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        if (farmer != null)
        {
            farmers.Remove(farmer);
            return Ok(farmers);
        }
        return NotFound("Farmer not found.");
    }

    // PUT: api/Farmer/update
    [HttpPut("update")] 
    public ActionResult<List<Farmer>> UpdateFarmer([FromBody] Farmer updatedFarmer)
    {
        var existingFarmer = farmers.FirstOrDefault(f => f.FarmerId == updatedFarmer.FarmerId);
        
        if (existingFarmer != null)
        {
            // Update the properties
            existingFarmer.FullName = updatedFarmer.FullName;
            existingFarmer.FarmName = updatedFarmer.FarmName;
            existingFarmer.Location = updatedFarmer.Location;
            existingFarmer.Province = updatedFarmer.Province;
            
            return Ok(farmers);
        }
        
        return NotFound("Farmer with that ID not found.");
    }
}