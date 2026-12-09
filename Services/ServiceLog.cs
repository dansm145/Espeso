using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Espeso.Services
{
        // ServiceLog: skriver/læser serviceLog.txt og læser samlet ladetid fra chargelog.txt.
        // chargelog.txt format pr. linje:  tidspunkt;standerId;regNr;minutter
        //   eksempel:                      2026-12-08 14:30;SN-001;AB12345;95
        public class ServiceLog
        {
            public const string TypeVisuelKontrol = "VISUAL_CHECK";
            public const string TypeService = "SERVICE";

            private const string ServiceFil = "serviceLog.txt";
            private const string LadeFil = "chargelog.txt";
            private const string Separator = ";";

            public class LogLinje
            {
                public DateTime Tidspunkt { get; set; }
                public string StanderId { get; set; }
                public string Person { get; set; }
                public string Type { get; set; }
                public string Detaljer { get; set; }
            }

            public void LogVisuelKontrol(string standerId, string person, string detaljer)
            {
                SkrivLoglinje(standerId, person, TypeVisuelKontrol, detaljer ?? "");
            }

            public void LogService(string standerId, string person, string detaljer)
            {
                SkrivLoglinje(standerId, person, TypeService, detaljer ?? "");
            }

            private void SkrivLoglinje(string standerId, string person, string type, string detaljer)
            {
                string linje = string.Join(Separator,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    standerId, person, type, detaljer);
                File.AppendAllText(ServiceFil, linje + Environment.NewLine);
            }

            public List<LogLinje> ServiceHistorik(string standerId)
            {
                var resultat = new List<LogLinje>();
                if (!File.Exists(ServiceFil))
                    return resultat;

                foreach (string linje in File.ReadAllLines(ServiceFil))
                {
                    string[] dele = linje.Split(Separator[0]);
                    if (dele.Length < 5 || dele[1] != standerId)
                        continue;

                    DateTime tidspunkt;
                    if (!DateTime.TryParse(dele[0], out tidspunkt))
                        continue;

                    resultat.Add(new LogLinje
                    {
                        Tidspunkt = tidspunkt,
                        StanderId = dele[1],
                        Person = dele[2],
                        Type = dele[3],
                        Detaljer = dele[4]
                    });
                }
                return resultat.OrderBy(l => l.Tidspunkt).ToList();
            }

            // Sidste service (både service og visuel kontrol).
            public DateTime? SidsteService(string standerId)
            {
                return ServiceHistorik(standerId)
                    .Select(l => (DateTime?)l.Tidspunkt)
                    .OrderByDescending(t => t)
                    .FirstOrDefault();
            }

        // Samlet ladetid i minutter, læst fra ladeLog.txt (START/STOP-linjer).
        public double SamletLadetidMinutter(string standerId)
        {
            if (!File.Exists(LadeFil))
                return 0;

            TimeSpan total = TimeSpan.Zero;

            foreach (string linje in File.ReadAllLines(LadeFil))
            {
                // Kun STOP-linjer har en varighed/ladetid.
                if (!linje.StartsWith("STOP:"))
                    continue;

                // Find "Varighed: HH:MM:SS" eller "Lade tid: HH:MM:SS".
                int idx = linje.IndexOf("Lade tid: ", StringComparison.Ordinal);
                if (idx < 0)
                    idx = linje.IndexOf("Varighed: ", StringComparison.Ordinal);

                if (idx < 0)
                    continue;

                string tidsTekst = linje.Substring(idx)
                    .Split('|')[0]                       // tag alt før næste |-kolonne
                    .Split(':')[0]                       // fjern "Lade tid"/"Varighed"-etiketten
                    ;
                // mere robust: udpak kun HH:MM:SS-delen
                string dele = linje.Substring(idx);
                int kolon = dele.IndexOf('|');
                string vaerdi = (kolon < 0 ? dele : dele.Substring(0, kolon))
                    .Trim()
                    .Replace("Lade tid:", "", StringComparison.Ordinal)
                    .Replace("Varighed:", "", StringComparison.Ordinal)
                    .Trim();

                TimeSpan varighed;
                if (TimeSpan.TryParseExact(vaerdi, @"hh\:mm\:ss",
                    System.Globalization.CultureInfo.InvariantCulture, out varighed))
                {
                    total += varighed;
                }
            }
            return total.TotalMinutes;
        }
    }
    
}