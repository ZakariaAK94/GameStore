using GameStore.Blazor.Converters;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameStore.Blazor.Models;

public class GameDetails
{
    public int Id { get; set; }
   
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2-50 characters")]
    public required string  Name { get; set; }
    
    [Required(ErrorMessage = "The Genre field is required")]
    [JsonConverter(typeof(StringConverter))]
    public string?  GenreId { get; set; }

    [Range(1,100, ErrorMessage = "Price must be between 1 and 100")]
    public decimal  Price { get; set; }    
    public DateOnly ReleaseDate { get; set; }

}
