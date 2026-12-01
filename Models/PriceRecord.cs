using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Models
{
    /// <summary>One hourly price point from the API.</summary>
    public record PriceRecord(DateTime TimeUtc, decimal PriceDkkPerMwh)
    {
        public decimal PriceDkkPerMwh => Math.Round(PriceDkkPerMwh / 1000m, 4);
    }
}
