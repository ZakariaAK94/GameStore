using GameStore.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GenresStore.API.Endpoints
{
    public static class GenresEndpoints
    {

        public static RouteGroupBuilder MapGenresEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("genres");

            // Get /genres
            group.MapGet("/", async (IGenreRepository genreRepository) 
                =>  await genreRepository.GetGenresAsync());
                        
            return group;
        }
    }



}