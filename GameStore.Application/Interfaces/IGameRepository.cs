using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using GameStore.Application.DTOs;

namespace GameStore.Application.Interfaces
{
    public interface IGameRepository
    {
        Task<IEnumerable<GameSummaryDTO>> GetGamesAsync();

        Task<GameDetailsDTO> AddGameAsync(CreateGameDTO newGame);

        Task<GameDetailsDTO?> GetGameAsync(int id);


        Task UpdateGameAsync(int id, UpdateGameDTO updatedGame);

        Task DeleteGameAsync(int id);
    }
}
