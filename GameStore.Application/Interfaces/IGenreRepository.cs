using GameStore.Application.DTOs;

namespace GameStore.Application.Interfaces
{
    public interface IGenreRepository
    {
        Task<IEnumerable<GenreDTO>> GetGenresAsync();
    }
}
