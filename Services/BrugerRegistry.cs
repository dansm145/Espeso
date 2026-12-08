using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Espeso.Models;

namespace Espeso.Services
{
    public class BrugerRegistry
    {
        // path relative to where the app runs; adjust if your file sits elsewhere
        private const string FilePath = @"Data\Users\brugere.json";
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public List<Bruger> HentAlle()
        {
            if (!File.Exists(FilePath))
                return new List<Bruger>();

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Bruger>>(json) ?? new List<Bruger>();
        }

        public Bruger FindBruger(string regNummer, string landekode)
        {
            foreach (Bruger b in HentAlle())
            {
                if (Normaliser(b.RegNummer) == Normaliser(regNummer)
                    && b.Landekode.ToUpper() == landekode.ToUpper())
                    return b;
            }
            return null;
        }

        public void GemBruger(Bruger bruger)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(FilePath)));
            List<Bruger> brugere = HentAlle();
            brugere.Add(bruger);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(brugere, JsonOptions));
        }

        // strips spaces/dashes and uppercases, same as EuPlateValidator does
        private string Normaliser(string regNummer)
        {
            return regNummer.Trim().Replace(" ", "").Replace("-", "").ToUpperInvariant();
        }
    }
}