using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Cache;

namespace Igromania.Web.Live;

public sealed class LiveContentClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    private static readonly HttpClient Http = CreateHttpClient();

    /// <summary>
    /// Sentinel stored in the runtime cache to remember a 404 from the upstream API.
    /// </summary>
    private static readonly object NotFoundMarker = new();

    private readonly IAppPolicyCache _cache;
    private readonly ILogger<LiveContentClient> _logger;

    public LiveContentClient(AppCaches appCaches, ILogger<LiveContentClient> logger)
    {
        _cache = appCaches.RuntimeCache;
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
        object cached = _cache.Get(cacheKey);
        if (cached is T cachedItem)
        {
            return cachedItem;
        }

        if (ReferenceEquals(cached, NotFoundMarker))
        {
            return null;
        }

        try
        {
            using HttpResponseMessage response = await Http.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _cache.Insert(cacheKey, () => NotFoundMarker, TimeSpan.FromMinutes(5));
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

            _cache.Insert(cacheKey, () => item, TimeSpan.FromMinutes(30));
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
