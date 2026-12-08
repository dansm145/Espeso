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

    private sealed record ApiResponse([property: JsonPropertyName("records")] List<RawRecord> Records);
    private sealed record RawRecord(
        [property: JsonPropertyName("TimeUTC")] DateTime TimeUtc,
        [property: JsonPropertyName("DayAheadPriceDKK")] decimal? DkkPerMwh);

    /// <summary>
    /// Fetches DK prices for the last 3 hours plus the next 14 hours in ONE request,
    /// averaged into hourly values in DKK/kWh. The Menu derives the current price
    /// and the next 12 hours from this single list.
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