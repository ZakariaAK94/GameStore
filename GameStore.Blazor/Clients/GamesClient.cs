using System.Threading.Tasks;
using GameStore.Blazor.Models;

namespace GameStore.Blazor.Clients
{
    public class GamesClient(HttpClient httpClient)
    {
        public async Task<GameSummary[]> GetGamesAsync() 
                   => await httpClient.GetFromJsonAsync<GameSummary[]>("games") ?? [];
        
        public async Task<GameDetails> GetGameAsync(int Id)
        => await httpClient.GetFromJsonAsync<GameDetails>($"games/{Id}") ?? throw new Exception("Could not find game!");
        
        public async Task AddGameAsync(GameDetails gameDetail)
        => await httpClient.PostAsJsonAsync("games", gameDetail);
        
         public async Task UpdateGameAsync(GameDetails updatedGame)
         => await httpClient.PutAsJsonAsync($"games/{updatedGame.Id}", updatedGame);        
         
        public async Task DeleteGameAsync(int Id)
        => await httpClient.DeleteAsync($"games/{Id}");
        
    }
    
}