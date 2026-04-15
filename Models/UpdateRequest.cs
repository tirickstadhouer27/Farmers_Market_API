using System.ComponentModel.DataAnnotations;

namespace Farmers_Market_Api.Models;

public class UpdateRequest
{
    [Required(AllowEmptyStrings = false)]
    public required string OldName { get; set; }

    [Required(AllowEmptyStrings = false)]
    public required string NewName { get; set; }
}