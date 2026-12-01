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
    private readonly HttpClient _http;

    public ElspotClient() => _http = new HttpClient();
    public ElspotClient(HttpClient http) => _http = http;

    private sealed record ApiResponse([property: JsonPropertyName("records")] List<RawRecord> Records);

    private sealed record RawRecord(
        [property: JsonPropertyName("TimeUTC")] DateTime TimeUtc,
        [property: JsonPropertyName("DayAheadPriceDKK")] decimal? DkkPerMwh);

    /// <summary>Fetches DK prices for the last 3 hours plus the next 14 hours in ONE request.</summary>
    public async Task<List<PriceRecord>> GetCurrentAndNextHoursAsync(string priceArea, int hoursAhead = 12, CancellationToken ct = default)
    {
        // Dynamic timestamps: the API resolves "now" server-side.
        string url = $"{BaseUrl}?start=now&startOffset=-PT3H&endOffset=PT{hoursAhead + 2}H" +
                     $"&filter={{\"PriceArea\":[\"{priceArea}\"]}}" +
                     $"&sort=TimeUTC asc&limit=500";

        Console.Error.WriteLine("DEBUG URL: " + url);   // TODO: fjern når det virker

        using var response = await GetWithRetryAsync(url, ct);
        response.EnsureSuccessStatusCode();

        string raw = await response.Content.ReadAsStringAsync(ct);
        Console.Error.WriteLine("DEBUG BODY: " + raw[..Math.Min(400, raw.Length)]);   // TODO: fjern når det virker

        var payload = System.Text.Json.JsonSerializer.Deserialize<ApiResponse>(raw);

        var records = payload?.Records ?? [];

        Console.Error.WriteLine($"DEBUG: {records.Count} rå records modtaget");   // TODO: fjern

        // 15-min resolution -> average into hourly values, and convert DKK/MWh -> DKK/kWh.
        // The server-side window (now-3h .. now+14h) already limits the range,
        // so no local-clock filtering is needed here.
        return records
            .Where(r => r.DkkPerMwh.HasValue)
            .GroupBy(r => r.TimeUtc.Date.AddHours(r.TimeUtc.Hour))
            .Select(g => new PriceRecord(g.Key, Math.Round(g.Average(r => r.DkkPerMwh!.Value) / 1000m, 4)))
            .OrderBy(p => p.TimeUtc)
            .ToList();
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