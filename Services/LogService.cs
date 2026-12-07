using System;
using System.IO;

namespace Espeso.Services
{
    public static class LogService
    {
        private static readonly char[] UgyldigeTegn = Path.GetInvalidFileNameChars();

        // Generel log i Data-mappen (fx fejl eller service-besøg)
        public static void Append(string linje)
        {
            string mappe = Path.Combine(AppContext.BaseDirectory, @"..\..\..\Data");
            Directory.CreateDirectory(mappe);
            File.AppendAllText(Path.Combine(mappe, "ladeLog.txt"), linje + Environment.NewLine);
        }

        // Kundens egen log: Data/Users/{reg.nr.}/ladeLog.txt
        public static void AppendTilBruger(string regNummer, string linje)
        {
            string sikkertNavn = string.Join("_", regNummer.Split(UgyldigeTegn)); // filnavn uden ulovlige tegn
            string mappe = Path.Combine(AppContext.BaseDirectory, @"..\..\..\Data\Users", sikkertNavn);
            Directory.CreateDirectory(mappe);
            File.AppendAllText(Path.Combine(mappe, "ladeLog.txt"), linje + Environment.NewLine);
        }
    }
}