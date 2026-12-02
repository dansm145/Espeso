using Espeso.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Espeso.Services;

public sealed class ElspotClient
{
    private const string BaseUrl = "https://api.energidataservice.dk/dataset/DayAheadPrices";
    private const string PriceArea = "DK1";   // Jylland/Fyn
    private readonly HttpClient _http;

    public ElspotClient() => _http = new HttpClient();
    public ElspotClient(HttpClient http) => _http = http;

    private sealed record ApiResponse([property: JsonPropertyName("records")] List<RawRecord> Records);

    private sealed record RawRecord(
        [property: JsonPropertyName("TimeUTC")] DateTime TimeUtc,
        [property: JsonPropertyName("DayAheadPriceDKK")] decimal? DkkPerMwh);

    /// <summary>
    /// Gets the CURRENT spot price for a price area, in DKK/kWh.
    /// Uses the exact 15-minute interval covering "now" (no hourly averaging).
    /// </summary>
    public async Task<decimal> GetCurrentPriceAsync(CancellationToken ct = default)
    {
        string url = $"{BaseUrl}?start=now&startOffset=-PT1H&endOffset=PT1H" +
                     $"&filter={{\"PriceArea\":[\"{PriceArea}\"]}}" +
                     $"&sort=TimeUTC desc&limit=100";

        List<RawRecord> records = await GetRecordsAsync(url, ct);

        var nowUtc = DateTime.UtcNow;

        // The interval covering now: start <= now < start + 15 min.
        var current = records
            .Where(r => r.DkkPerMwh.HasValue)
            .FirstOrDefault(r => r.TimeUtc <= nowUtc && nowUtc < r.TimeUtc.AddMinutes(15));

        // Fallback: newest published interval if the current one is not out yet.
        current ??= records
            .Where(r => r.DkkPerMwh.HasValue)
            .OrderByDescending(r => r.TimeUtc)
            .FirstOrDefault();

        if (current is null || !current.DkkPerMwh.HasValue)
            throw new InvalidOperationException("Ingen DK1-priser tilgængelige.");

        // DKK/MWh -> DKK/kWh
        return Math.Round(current.DkkPerMwh.Value / 1000m, 4);
    }

    /// <summary>
    /// Gets the UPCOMING hours (default 12) for a price area as hourly records,
    /// starting from the hour after the current one.
    /// </summary>
    public async Task<List<PriceRecord>> GetUpcomingHoursAsync(
        int hoursAhead = 12, CancellationToken ct = default)
    {
        var upcoming = await GetHourlyPricesAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var currentHour = nowUtc.Date.AddHours(nowUtc.Hour);

        return upcoming
            .Where(p => p.TimeUtc >= currentHour.AddHours(1))
            .Take(hoursAhead)
            .ToList();
    }

    /// <summary>
    /// Fetches DK prices for the last 3 hours plus the next 14 hours in ONE request,
    /// averaged into hourly values in DKK/kWh.
    /// </summary>
    public async Task<List<PriceRecord>> GetHourlyPricesAsync(CancellationToken ct = default)
    {
        // Dynamic timestamps: the API resolves "now" server-side.
        string url = $"{BaseUrl}?start=now&startOffset=-PT3H&endOffset=PT14H" +
                     $"&filter={{\"PriceArea\":[\"{PriceArea}\"]}}" +
                     $"&sort=TimeUTC asc&limit=500";

        List<RawRecord> records = await GetRecordsAsync(url, ct);

        // 15-min resolution -> average into hourly values, and convert DKK/MWh -> DKK/kWh.
        return records
            .Where(r => r.DkkPerMwh.HasValue)
            .GroupBy(r => r.TimeUtc.Date.AddHours(r.TimeUtc.Hour))
            .Select(g => new PriceRecord(
                g.Key,
                Math.Round(g.Average(r => r.DkkPerMwh!.Value) / 1000m, 4)))
            .OrderBy(p => p.TimeUtc)
            .ToList();
    }

    private async Task<List<RawRecord>> GetRecordsAsync(string url, CancellationToken ct)
    {
        using var response = await GetWithRetryAsync(url, ct);
        response.EnsureSuccessStatusCode();

        string raw = await response.Content.ReadAsStringAsync(ct);
        var payload = System.Text.Json.JsonSerializer.Deserialize<ApiResponse>(raw);
        return payload?.Records ?? [];
    }

    private async Task<HttpResponseMessage> GetWithRetryAsync(string url, CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            var response = await _http.GetAsync(url, ct);

            if (response.StatusCode != HttpStatusCode.TooManyRequests)
                return response;

            int waitSeconds = 30 * attempt;
            if (response.Headers.RetryAfter?.Delta is TimeSpan delta)
                waitSeconds = (int)Math.Ceiling(delta.TotalSeconds) + 1;

            response.Dispose();

            if (attempt >= 4)
                throw new HttpRequestException("API'en er overbelastet (429) efter 4 forsøg.");

            Console.Error.WriteLine($"429 fra API'en, venter {waitSeconds} sekunder (forsøg {attempt}/4)...");
            await Task.Delay(TimeSpan.FromSeconds(waitSeconds), ct);
        }
    }
}