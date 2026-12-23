using FourthTaskItransition.LogicGame;
using System.Runtime.CompilerServices;

GameObjects gameObjects = GameObjects.Paper;
Game game = new(gameObjects);

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async (context) => await LoadGame(context));

app.Run();

async Task LoadGame(HttpContext context)
{
    var response = context.Response;
    try
    {
        response.ContentType = "text/html; charset=utf-8";
        string pagePath = "C:\\Users\\Константин\\Desktop\\Itransition\\FourthTaskItransition\\FourthTaskItransition\\Styles\\html\\start_game_page.html";
        await response.SendFileAsync(pagePath);
    }
    catch (Exception ex)
    {
        await response.WriteAsync($"Error: exception {ex}");
    }
    

}

