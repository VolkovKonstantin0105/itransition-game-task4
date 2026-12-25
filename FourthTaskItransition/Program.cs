using FourthTaskItransition.LogicGame;
using FourthTaskItransition.controllers;
using System.Text;

List<string> gameObjects = new List<string>()
{
    "Камень", "Ножницы", "Бумага"
};

string[] beautyNames = new[]
{
    "Осирис", "Огонь", "Борг", "Вихрь", "Гром", "Алмаз",
    "Дракон", "Феникс", "Титан", "Кобра", "Гаргамель"
};

string startPagePath = Path.Combine(AppContext.BaseDirectory, "Styles", "html", "start_game_page.html");
string settingsPagePath = Path.Combine(AppContext.BaseDirectory, "Styles", "html", "settings_game_page.html");

Game game = new(gameObjects);
ButtonControllers buttonControllers = new ButtonControllers();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async (HttpContext context, IWebHostEnvironment env) => await LoadPage(context, "", startPagePath));
app.MapPost("/", async (HttpContext context) => await StartGameLogic(context));
app.MapGet("/settings", async (HttpContext context, IWebHostEnvironment env) => await LoadSettingsPage(context, ""));
app.MapPost("/settings", async (HttpContext context) => await SettingsGameLogic(context));

app.Run();

async Task<string> BuildButtonsHtml()
{
    var sb = new StringBuilder();
    var list = game.GetObjects();
    for (int i = 0; i < list.Count; i++)
    {
        sb.Append("<div class=\"item-container\">");
        sb.Append($"<button type=\"submit\" class=\"style_stone\" name=\"action\" value=\"{list[i]}\">Выбрать</button>");
        sb.Append($"{list[i]}</div>");
    }
    return sb.ToString();
}

async Task<string> BuildSettingsListHtml()
{
    var sb = new StringBuilder();
    var list = game.GetObjects();
    for (int i = 0; i < list.Count; i++)
    {
        sb.Append("<div class=\"item-container\">");
        sb.Append($"<span class=\"me-3\">{list[i]}</span>");
        sb.Append("<form method=\"post\" action=\"/settings\" style=\"display:inline\">");
        sb.Append($"<input type=\"hidden\" name=\"action\" value=\"up\" />");
        sb.Append($"<input type=\"hidden\" name=\"index\" value=\"{i}\" />");
        sb.Append("<button type=\"submit\" class=\"btn btn-sm btn-secondary\">↑</button>");
        sb.Append("</form>");
        sb.Append("<form method=\"post\" action=\"/settings\" style=\"display:inline\">");
        sb.Append($"<input type=\"hidden\" name=\"action\" value=\"down\" />");
        sb.Append($"<input type=\"hidden\" name=\"index\" value=\"{i}\" />");
        sb.Append("<button type=\"submit\" class=\"btn btn-sm btn-secondary\">↓</button>");
        sb.Append("</form>");
        if (list.Count > 3)
        {
            sb.Append("<form method=\"post\" action=\"/settings\" style=\"display:inline\">");
            sb.Append($"<input type=\"hidden\" name=\"action\" value=\"remove\" />");
            sb.Append($"<input type=\"hidden\" name=\"index\" value=\"{i}\" />");
            sb.Append("<button type=\"submit\" class=\"btn btn-sm btn-danger\">×</button>");
            sb.Append("</form>");
        }
        sb.Append("</div>");
    }
    return sb.ToString();
}

async Task LoadSettingsPage(HttpContext context, string resultText)
{
    var response = context.Response;
    response.ContentType = "text/html; charset=utf-8";
    string html = await File.ReadAllTextAsync(settingsPagePath);
    html = html.Replace("{{LIST}}", await BuildSettingsListHtml());
    html = html.Replace("{{RESULT}}", resultText);
    await response.WriteAsync(html);
}

async Task LoadPage(HttpContext context, string text, string path)
{
    var response = context.Response;
    response.ContentType = "text/html; charset=utf-8";
    try
    {
        string html = await File.ReadAllTextAsync(path);
        html = html.Replace("{{RESULT}}", text);
        if (path == startPagePath)
        {
            html = html.Replace("{{BUTTONS}}", await BuildButtonsHtml());
        }
        await response.WriteAsync(html);
    }
    catch (Exception ex)
    {
        await response.WriteAsync($"Error: {ex}");
    }
}

async Task SettingsGameLogic(HttpContext context)
{
    var form = await context.Request.ReadFormAsync();
    string action = form["action"].ToString();
    string indexStr = form["index"].ToString();
    string newName = form["game_object"].ToString();

    if (action == "up")
    {
        int index = Convert.ToInt32(indexStr);
        game.MoveUp(index);
    }
    else if (action == "down")
    {
        int index = Convert.ToInt32(indexStr);
        game.MoveDown(index);
    }
    else if (action == "remove")
    {
        int index = Convert.ToInt32(indexStr);
        game.RemoveAt(index);
    }
    else if (action == "add")
    {
        string name = newName;
        if (string.IsNullOrWhiteSpace(name))
        {
            var list = game.GetObjects();
            int k = list.Count;
            while (k < beautyNames.Length && list.Contains(beautyNames[k]))
                k++;
            if (k < beautyNames.Length)
                name = beautyNames[k];
            else
                name = beautyNames[list.Count % beautyNames.Length];
        }
        game.AddObject(name.Trim());
    }
    else if (action == "reset")
    {
        game.SetObjects(new List<string> { "Камень", "Ножницы", "Бумага" });
    }

    await LoadSettingsPage(context, "Настройки сохранены");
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

        string resultGameText = GenerateResultGameText(resultGame, "");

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