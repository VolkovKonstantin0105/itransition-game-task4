using FourthTaskItransition.LogicGame;
using FourthTaskItransition.controllers;

List<string> gameObjects = new List<string>()
{
    "stone", "sheath", "paper"
};
string startPagePath = "C:\\Users\\Константин\\Desktop\\Itransition\\FourthTaskItransition\\FourthTaskItransition\\Styles\\html\\start_game_page.html";
string settingsPagePath = "C:\\Users\\Константин\\Desktop\\Itransition\\FourthTaskItransition\\FourthTaskItransition\\Styles\\html\\start_game_page.html";

Game game = new(gameObjects);
ButtonControllers buttonControllers = new ButtonControllers();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async (HttpContext context, IWebHostEnvironment env) => await LoadPage(context, "", startPagePath));
app.MapPost("/", async (HttpContext context) => await StartGameLogic(context));
app.MapGet("/settings", async (HttpContext context, IWebHostEnvironment env) => await LoadPage(context, "", settingsPagePath)); 


app.Run();

async Task LoadPage(HttpContext context, string text, string path)
{
    var response = context.Response;
    response.ContentType="text/html; charset=utf-8";
    try
    {
        string html = await File.ReadAllTextAsync(path);
        html = html.Replace("{{RESULT}}", text);
        await response.WriteAsync(html);
    }
    catch (Exception ex)
    {
        await response.WriteAsync($"Error: {ex}");
    }
}
async Task StartGameLogic(HttpContext context)
{
    var response = context.Response;
    try
    {
        var form = await context.Request.ReadFormAsync();
        string? action = form["action"];

        var playerObject = await buttonControllers.GetPlayerObject(action);

        game.SetPlayerObject(playerObject);

        int resultGame = await game.Play();
        var machineObject = game.GetMachineObject();

        string resultGameText = "";
        resultGameText = GenerateResultGameText(resultGame, resultGameText);

        await LoadPage(context, resultGameText + " Объект противника: " + machineObject, startPagePath);
    }
    catch (Exception ex)
    {
        await response.WriteAsync($"Error: exception {ex}");
    }
}
string GenerateResultGameText(int resultGame, string resultGameText)
{
    switch (resultGame)
    {
        case -1:
            resultGameText = "Вы проиграли";
            break;
        case 0:
            resultGameText = "Ничья";
            break;
        case 1:
            resultGameText = "Вы победили";
            break;
    }
    return resultGameText;
}