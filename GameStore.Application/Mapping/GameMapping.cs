using GameStore.Application.DTOs;
using GameStore.Domain.Entities;

namespace GameStore.Application.Mapping
{
    public static class GameMapping
    {
        
        public static Game ToEntity(this CreateGameDTO gameDTO)
        {
            Game game = new()
            {
                    Name = gameDTO.Name,
                    GenreId = gameDTO.GenreId,
                    Price = gameDTO.Price,
                    ReleaseDate = gameDTO.ReleaseDate
            };

            return game;
        }

        public static Game ToEntity(this UpdateGameDTO gameDTO, int id)
        {
            Game game = new()
            {
                    Id= id,
                    Name = gameDTO.Name,
                    GenreId = gameDTO.GenreId,
                    Price = gameDTO.Price,
                    ReleaseDate = gameDTO.ReleaseDate
            };

            return game;
        }

         public static GameSummaryDTO ToGameSummaryDto(this Game game)
        {
            return new GameSummaryDTO (
                    game.Id,
                    game.Name,
                    game.Genre!.Name,
                    game.Price,
                    game.ReleaseDate
            );
        }    

        
         public static GameDetailsDTO ToGameDetailsDto(this Game game)
        {
            return new GameDetailsDTO (
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate
            );
        }  
        
    }
}