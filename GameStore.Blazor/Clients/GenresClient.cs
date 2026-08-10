using GameStore.Blazor.Models;

namespace GameStore.Blazor.Clients
{
    public class GenresClient(HttpClient httpClient)
    {
        public async Task<Genre[]> GetGenresAsync()
         => await httpClient.GetFromJsonAsync<Genre[]>("genres") ?? [];
        
    }
}