using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Espeso.Models
{
    public class EuPlateValidator
    {
        private sealed record PlateInfo(string Code, string Country, int MinLength, int MaxLength);

        private static readonly List<PlateInfo> Plates = new()
    {
        new("DK",  "Denmark",         7, 7),
        new("D",   "Germany",         4, 8),
        new("F",   "France",          7, 7),
        new("I",   "Italy",           7, 7),
        new("E",   "Spain",           7, 7),
        new("NL",  "Netherlands",     6, 8),
        new("B",   "Belgium",         7, 7),
        new("S",   "Sweden",          6, 6),
        new("A",   "Austria",         6, 7),
        new("PL",  "Poland",          6, 7),
        new("CZ",  "Czech Republic",  7, 8),
        new("SK",  "Slovakia",        7, 7),
        new("H",   "Hungary",         6, 7),
        new("RO",  "Romania",         7, 8),
        new("BG",  "Bulgaria",        7, 7),
        new("GR",  "Greece",          6, 7),
        new("P",   "Portugal",        6, 6),
        new("FIN", "Finland",         6, 7),
        new("IRL", "Ireland",         7, 9),
        new("L",   "Luxembourg",      6, 6),
        new("EST", "Estonia",         6, 7),
        new("LV",  "Latvia",          6, 7),
        new("LT",  "Lithuania",       6, 6),
        new("SLO", "Slovenia",        6, 8),
        new("HR",  "Croatia",         6, 8),
        new("CY",  "Cyprus",          6, 6),
        new("M",   "Malta",           6, 6),
        new("UK",  "United Kingdom",  7, 7),
    };

        /// <summary>
        /// The one method to call: validates a plate for a given country.
        /// Checks that the plate is non-empty, only contains letters/digits/separators,
        /// and has a valid length for the country.
        /// </summary>
        public static bool Validate(string plate, string countryCode)
        {
            //Basic input checks
            if (string.IsNullOrWhiteSpace(plate))
                return false;

            //Look up the country
            var info = Plates.FirstOrDefault(
                p => p.Code.Equals(countryCode, System.StringComparison.OrdinalIgnoreCase));

            if (info == null)
                return false; // unknown country code

            //Normalize: trim, strip spaces/dashes, uppercase
            string cleaned = plate.Trim().Replace(" ", "").Replace("-", "").ToUpperInvariant();

            if (cleaned.Length == 0)
                return false;

            //Only letters and digits allowed
            if (!cleaned.All(char.IsLetterOrDigit))
                return false;

            //Length check for the country
            return cleaned.Length >= info.MinLength && cleaned.Length <= info.MaxLength;
        }
    }
}
