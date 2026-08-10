using System.ComponentModel.DataAnnotations;

namespace GameStore.Application.DTOs
{
    public record class CreateGameDTO
    (
        [Required][MaxLength(50)] string Name,
        [Required] int GenreId,
        [Range(1, 100)] decimal Price,
        DateOnly ReleaseDate
    );
}