using GameStore.Application.DTOs;
using GameStore.Domain.Entities;

namespace GameStore.Application.Mapping
{
    public static class GenreMapping
    {
        
        public static GenreDTO ToDTO(this Genre genre)
        {
            return new GenreDTO
            (
                genre.Id,
                genre.Name
            );           

        }

    }
}