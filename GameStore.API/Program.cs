using GameStore.API.Endpoints;
using GameStore.Application.Interfaces;
using GameStore.Infrastracture.Context;
using GameStore.Infrastracture.Repositories;
using GenresStore.API.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameStoreContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();

var app = builder.Build();

app.MapGamesEndpoints();
app.MapGenresEndpoints();
app.Run();
