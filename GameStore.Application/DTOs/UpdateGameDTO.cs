using System.ComponentModel.DataAnnotations;

namespace GameStore.Application.DTOs
{
    public record class UpdateGameDTO
    (
        [Required][MaxLength(50)]string Name,
        [Required]int GenreId,
        [Range(1,100)] decimal Price,
        DateOnly ReleaseDate
    );
}