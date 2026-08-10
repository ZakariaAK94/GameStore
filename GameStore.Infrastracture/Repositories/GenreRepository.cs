using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Application.Mapping;
using GameStore.Domain.Entities;
using GameStore.Infrastracture.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Infrastracture.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private GameStoreContext _context;
        public GenreRepository(GameStoreContext context)
        {
            _context= context;
        }
        public async Task<IEnumerable<GenreDTO>> GetGenresAsync()
        {
           return await _context.Genres
                           .Select(genre => genre.ToDTO())
                           .AsNoTracking()
                           .ToListAsync();
        }
    }
}
