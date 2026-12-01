using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Presentation
{
    using Espeso.Models;
    public static class PricePrinter
    {
        public static void Print(IReadOnlyList<PriceRecord> prices, string priceArea)
        {
            for (int i = 0; i < prices.Count; i++)
            {
                var p = prices[i];
                string time = p.TimeUtc.ToLocalTime().ToString("HH:mm");
                string label = i == 0 ? "NU  " : "    ";
                Console.WriteLine($"{label}{time}  {p.PriceDkkPerKwh,8:F4} DKK/kWh");
            }

            if (prices.Count > 0)
            {
                decimal min = prices.Min(p => p.PriceDkkPerKwh);
                decimal max = prices.Max(p => p.PriceDkkPerKwh);
                Console.WriteLine($"Lavest: {min:F4}  Højest: {max:F4} DKK/kWh  ({priceArea})");
            }
        }

    }
}
