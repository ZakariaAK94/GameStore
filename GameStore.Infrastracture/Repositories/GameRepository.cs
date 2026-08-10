using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using GameStore.Infrastracture.Context;
using Microsoft.EntityFrameworkCore;
using GameStore.Application.Mapping;

namespace GameStore.Infrastracture.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly GameStoreContext _context;
        public GameRepository(GameStoreContext context)
        {
            _context =  context;
        }
        public async Task<GameDetailsDTO> AddGameAsync(CreateGameDTO newGame)
        {
            Game game = newGame.ToEntity();

            _context.Games.Add(game);
            await _context.SaveChangesAsync();

            return game.ToGameDetailsDto();
        }

        public async Task DeleteGameAsync(int id)
        {
            await _context.Games
                 .Where(game => game.Id == id)
                 .ExecuteDeleteAsync();
        }

        public async Task<GameDetailsDTO?> GetGameAsync(int id)
        {
            Game? game = await _context.Games.FindAsync(id);

            if (game is null)
                return null;

            return game.ToGameDetailsDto();
        }

        public async Task<IEnumerable<GameSummaryDTO>> GetGamesAsync()
        {
            return await _context.Games
                           .Include(game => game.Genre)
                           .Select(game => game.ToGameSummaryDto())
                           .AsNoTracking()
                           .ToListAsync();
        }

        public async Task UpdateGameAsync(int id, UpdateGameDTO updatedGame)
        {
            Game? existingGame = await _context.Games.FindAsync(id);

            if (existingGame is null)
            {
                throw new KeyNotFoundException($"Game {id} not found.");
            }


            _context.Entry(existingGame)
                        .CurrentValues
                        .SetValues(updatedGame.ToEntity(id));


            await _context.SaveChangesAsync();

        }
    }
}
