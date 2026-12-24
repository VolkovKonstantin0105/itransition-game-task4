using FourthTaskItransition.LogicGame;
using FourthTaskItransition.controllers;

List<string> gameObjects = new List<string>()
{
    "stone", "sheath", "paper"
};
Game game = new(gameObjects);
ButtonControllers buttonControllers = new ButtonControllers();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async (HttpContext context, IWebHostEnvironment env) => await LoadHtmlPage(context, ""));
app.MapPost("/", async (HttpContext context) => await StartGameLogic(context));
//app.MapGet("/settings", async (HttpContext context, IWebHostEnvironment env) => await LoadHtmlPage(context, "")); 

app.Run();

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

        await LoadHtmlPage(context, resultGameText + " Объект противника: " + machineObject);
    }
    catch (Exception ex)
    {
        await response.WriteAsync($"Error: exception {ex}");
    }
}

async Task LoadHtmlPage(HttpContext context, string resultText)
{
    var response = context.Response;
    response.ContentType = "text/html; charset=utf-8";
    string pagePath = "C:\\Users\\Константин\\Desktop\\Itransition\\FourthTaskItransition\\FourthTaskItransition\\Styles\\html\\start_game_page.html";

    string html = await File.ReadAllTextAsync(pagePath);
    html = html.Replace("{{RESULT}}", resultText);

    await response.WriteAsync(html);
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