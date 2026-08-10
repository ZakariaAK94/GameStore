using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Endpoints
{
     public static class GameEndpoints
    {
        private static string GetGameEndpointName = "GetGame";

        public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("games");

            // Get /games
            group.MapGet("/", async (IGameRepository gameRepository)
                => Results.Ok(await gameRepository.GetGamesAsync()));
                                                                            

            // Get one Game by Id
            group.MapGet("/{id:int}", async (int id, IGameRepository gameRepository) => 
            {
                var game = await gameRepository.GetGameAsync(id);                 
                return game is null ? Results.NotFound() : Results.Ok(game);
                }
            ).WithName(GetGameEndpointName);

            // Post create new Game
            group.MapPost("/", async (CreateGameDTO newGame, IGameRepository gameRepository) =>
            {
                
                var game = await gameRepository.AddGameAsync(newGame);

                return Results.CreatedAtRoute(GetGameEndpointName, new{id=game.Id}, game); 
            });

            // Put update existent Game
            group.MapPut("/{id:int}", async (int id, UpdateGameDTO updateGame, IGameRepository gameRepository) =>
            {
                await gameRepository.UpdateGameAsync(id, updateGame);

                return Results.NoContent(); 
            });

            // Delete a game
            group.MapDelete("/{id:int}", async (int id, IGameRepository gameRepository) =>
            {
                await gameRepository.DeleteGameAsync(id);

                return Results.NoContent();
            });
                        
            return group;
        }
    }


}