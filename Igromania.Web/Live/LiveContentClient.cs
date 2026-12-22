using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Igromania.Web.Live;

public sealed class LiveContentClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    private static readonly HttpClient Http = CreateHttpClient();

    private readonly IMemoryCache _cache;
    private readonly ILogger<LiveContentClient> _logger;

    public LiveContentClient(IMemoryCache cache, ILogger<LiveContentClient> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public Task<LiveMaterial> GetMaterialAsync(string kind, int id)
    {
        string segment = kind switch
        {
            "article" => "articles",
            "review" => "reviews",
            "news" => "news",
            _ => null
        };
        if (segment is null)
        {
            return Task.FromResult<LiveMaterial>(null);
        }

        return GetAsync<LiveMaterial>($"api/v3/{segment}/{id}/", $"live-material-{kind}-{id}", id, item => item.Id);
    }

    public Task<LiveGame> GetGameAsync(int id) =>
        GetAsync<LiveGame>($"api/v3/games/{id}/", $"live-game-{id}", id, item => item.Id);

    private async Task<T> GetAsync<T>(string url, string cacheKey, int expectedId, Func<T, int> getId)
        where T : class
    {
        if (_cache.TryGetValue(cacheKey, out T cached))
        {
            return cached;
        }

        try
        {
            using HttpResponseMessage response = await Http.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _cache.Set(cacheKey, (T)null, TimeSpan.FromMinutes(5));
                return null;
            }

            if (response.IsSuccessStatusCode is false)
            {
                _logger.LogWarning(
                    "Live content request {Url} returned HTTP {StatusCode}.",
                    url,
                    (int)response.StatusCode);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync();
            T item = await JsonSerializer.DeserializeAsync<T>(stream, SerializerOptions);
            if (item is null || getId(item) != expectedId)
            {
                return null;
            }

            _cache.Set(cacheKey, item, TimeSpan.FromMinutes(30));
            return item;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(exception, "Could not load live content from {Url}.", url);
            return null;
        }
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri("https://www.igromania.ru/"),
            Timeout = TimeSpan.FromSeconds(20)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/130.0 Safari/537.36");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        return client;
    }
}
