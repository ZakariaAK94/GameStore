using GameStore.Blazor.Clients;
using GameStore.Blazor.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

var GameStoreUrlApi = builder.Configuration["GameStoreApiUrl"] ?? 
    throw new Exception("GameStoreUrlApi is not set");

builder.Services.AddHttpClient<GamesClient>(
    client => client.BaseAddress = new Uri(GameStoreUrlApi)
    );
    
builder.Services.AddHttpClient<GenresClient>(
     client => client.BaseAddress = new Uri(GameStoreUrlApi)
);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseStaticFiles();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
