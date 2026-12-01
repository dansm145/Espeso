using Espeso.Presentation;
using Espeso.Services;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        // DK1 = Jylland/Fyn (default), DK2 = Sjælland
        string priceArea = args.Length > 0 && args[0].Equals("DK2", StringComparison.OrdinalIgnoreCase) ? "DK2" : "DK1";

        const int maxAttempts = 3;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                var client = new ElspotClient();
                var prices = await client.GetCurrentAndNextHoursAsync(priceArea);

                if (prices.Count == 0)
                {
                    Console.Error.WriteLine($"Ingen priser fundet for {priceArea}.");
                    return 2;
                }

                PricePrinter.Print(prices, priceArea);
                return 0;
            }
            catch (HttpRequestException ex) when (attempt < maxAttempts && ex.Message.Contains("429"))
            {
                Console.Error.WriteLine("API'en er overbelastet (429), venter 30 sekunder og prøver igen...");
                await Task.Delay(TimeSpan.FromSeconds(30));
            }
            catch (HttpRequestException ex)
            {
                Console.Error.WriteLine($"Netværksfejl: {ex.Message}");
                return 1;
            }
        }

        Console.Error.WriteLine("API'en svarer ikke lige nu. Prøv igen om et par minutter.");
        return 1;
    }
}



