using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Models
{
    public class PriceRecord
    {
        public DateTime TimeUtc { get; init; }
        public decimal PricePerKwhDkk { get; init; }

        public PriceRecord(DateTime timeUtc, decimal pricePerKwhDkk)
        {
            TimeUtc = timeUtc;
            PricePerKwhDkk = pricePerKwhDkk;
        }
    }
}
