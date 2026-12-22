using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Igromania.Web.ViewModels.Game;
using Microsoft.AspNetCore.Hosting;

namespace Igromania.Web.Games;

public sealed class GameCatalog
{
    private readonly IReadOnlyList<GameEntry> _games;
    private readonly Dictionary<int, GameEntry> _byId;

    public GameCatalog(IWebHostEnvironment environment)
    {
        string path = Path.Combine(environment.ContentRootPath, "App_Data", "games.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        _games = JsonSerializer.Deserialize<List<GameEntry>>(System.IO.File.ReadAllText(path), options)
            ?? new List<GameEntry>();
        _byId = _games.GroupBy(game => game.Id).ToDictionary(group => group.Key, group => group.First());
    }

    public IReadOnlyList<GameEntry> All => _games;

    public GameEntry Find(int id) => _byId.TryGetValue(id, out GameEntry game) ? game : null;

    public GameEntry FindBySlug(string slug) =>
        _games.FirstOrDefault(game => string.Equals(game.Slug, slug, StringComparison.OrdinalIgnoreCase));
}
