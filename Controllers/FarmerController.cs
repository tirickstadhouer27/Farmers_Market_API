using Farmers_Market_Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Farmers_Market_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmerController : ControllerBase
{
    // Static list to persist data while the app is running
    private static readonly List<Farmer> farmers = new List<Farmer> 
{ 
    new Farmer(1, "Ibuk", "Ibuk Farms", "Bloemfontein", "Free State"),
    new Farmer(2, "Zeem", "Zeem Garden", "Cape Town", "Western Cape"),
    new Farmer(3, "Deem", "Deem Poultry", "Johannesburg", "Gauteng")
};

    [HttpGet]
    public ActionResult<List<string>> GetListOfFarmers()
    {
        return Ok(farmers);
    }

    [HttpPost]
    public ActionResult<List<string>> CreateFarmer([FromBody] string name)
    {
        farmers.Add(name);
        return Ok(farmers);
    }

    [HttpDelete]
    public ActionResult<List<string>> Delete([FromQuery] string name)
    {
        if (farmers.Contains(name))
        {
            farmers.Remove(name);
            return Ok(farmers);
        }
        return NotFound("Farmer not found.");
    }

    // Changed to HttpPut as it is standard for updates
    [HttpPut("update")] 
    public ActionResult<List<string>> UpdateFarmer([FromBody] UpdateRequest request)
    {
        if (farmers.Contains(request.OldName))
        {
            var index = farmers.IndexOf(request.OldName);
            farmers[index] = request.NewName;
            return Ok(farmers);
        }
        return NotFound("The original name was not found in the list.");
    }
}