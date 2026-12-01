using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Models
{
    /// <summary>One hourly price point from the API.</summary>
    public class PriceRecord(DateTime timeUtc, decimal priceDkkPerKwh)
    {
        public DateTime TimeUtc { get; set; }
        public decimal Price { get; set; } 
        }
}
