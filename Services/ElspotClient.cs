using Espeso.Models;
using System;
using System.Collections.Generic;
namespace Espeso.Services;

using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
public sealed class ElspotClient
{
    private const string BaseUrl = "https://api.energidataservice.dk/dataset/Elspotprices";
    private readonly HttpClient _http;

    public ElspotClient() => _http = new HttpClient();
    public ElspotClient(HttpClient http) => _http = http;

    private sealed record ApiResponse([property: JsonPropertyName("records")] List<RawRecord> Records);
    private sealed record RawRecord(
        [property: JsonPropertyName("TimeUTC")] DateTime? TimeUtc,
        [property: JsonPropertyName("HourUTC")] DateTime? HourUtc,
        [property: JsonPropertyName("SpotPriceDKK")] decimal? Dkk);

    public async Task<IReadOnlyList<PriceRecord>> GetPricesAsync(DateOnly date, string priceArea, CancellationToken ct = default)
    {
        string start = date.ToString("yyyy-MM-dd") + "T00:00";
        string end = date.AddDays(1).ToString("yyyy-MM-dd") + "T00:00";

        string url = $"{BaseUrl}?start={start}&end={end}" +
                     $"&filter={{\"PriceArea\":[\"{priceArea}\"]}}" +
                     $"&sort=HourUTC asc&limit=500";

        using var response = await _http.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: ct);

        return payload?.Records?
            .Select(r => new PriceRecord(r.TimeUtc ?? r.HourUtc ?? default, r.Dkk ?? 0m))
            .OrderBy(p => p.TimeUtc)
            .ToList() ?? [];
    }

    /// <summary>The current hour's price plus the next 12 hours.
    /// Reads today and tomorrow to cover midnight crossings.</summary>
    public async Task<List<PriceRecord>> GetCurrentAndNextHoursAsync(string priceArea, int hoursAhead = 12, CancellationToken ct = default)
    {
        var nowUtc = DateTimeOffset.UtcNow;
        var denmark = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        var nowDk = TimeZoneInfo.ConvertTime(nowUtc, denmark);

        var today = await GetPricesAsync(DateOnly.FromDateTime(nowDk.DateTime), priceArea, ct);
        var tomorrow = await GetPricesAsync(DateOnly.FromDateTime(nowDk.DateTime.AddDays(1)), priceArea, ct);

        return today.Concat(tomorrow)
            .Where(p => p.TimeUtc > nowUtc.UtcDateTime.Subtract(TimeSpan.FromHours(1))
                     && p.TimeUtc <= nowUtc.AddHours(hoursAhead).UtcDateTime)
            .OrderBy(p => p.TimeUtc)
            .ToList();
    }
}
