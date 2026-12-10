using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Espeso.Models;

namespace Espeso.Services
{
    public class BrugerRegistry
    {
        // path relative to where the app runs; adjust if your file sits elsewhere
        private static readonly string FilePath =
    Path.Combine(AppContext.BaseDirectory, "Data", "Users", "brugere.json");
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public List<Bruger> HentAlle()
        {
            if (!File.Exists(FilePath))
                return new List<Bruger>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Bruger>();

            try
            {
                return JsonSerializer.Deserialize<List<Bruger>>(json) ?? new List<Bruger>();
            }
            catch (JsonException)
            {
                // corrupt or hand-edited file: start fresh rather than crash
                return new List<Bruger>();
            }
        }

        public Bruger FindBruger(string regNummer, string landekode)
        {
            //Console.WriteLine("[DEBUG] læser fra: " + Path.GetFullPath(FilePath));
            //Console.WriteLine("[DEBUG] fil findes: " + File.Exists(FilePath));

            foreach (Bruger b in HentAlle())
            {
                if (Normaliser(b.RegNummer) == Normaliser(regNummer)
                    && NormaliserKode(b.Landekode) == NormaliserKode(landekode))
                    return b;
            }
            return null;
        }

        public void GemBruger(Bruger bruger)
        {
            // Always read/save reg.nr. as if caps lock was on.
            bruger.RegNummer = Normaliser(bruger.RegNummer);
            bruger.Landekode = NormaliserKode(bruger.Landekode);

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(FilePath)));
            List<Bruger> brugere = HentAlle();
            brugere.Add(bruger);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(brugere, JsonOptions));
        }

        // Creates a new user with an encrypted (hashed) PIN.
        public void GemNyBruger(string regNummer, string landekode, string pin)
        {
            string salt = NySalt();
            var bruger = new Bruger
            {
                RegNummer = Normaliser(regNummer),
                Landekode = NormaliserKode(landekode),
                PinSalt = salt,
                Pin = HashPin(pin, salt)
            };
            GemBruger(bruger);
        }

        // Checks a typed PIN against the stored hash.
        public bool TjekPin(Bruger bruger, string indtastetPin)
        {
            if (bruger == null || string.IsNullOrEmpty(bruger.PinSalt))
                return false;   // old record without salt: fail safely

            return HashPin(indtastetPin, bruger.PinSalt) == bruger.Pin;
        }

        // SHA-256 with salt. Same PIN + same salt = same hash.
        private static string HashPin(string pin, string salt)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(salt + pin));
            return Convert.ToHexString(bytes);
        }

        private static string NySalt()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(16);
            return Convert.ToHexString(bytes);
        }

        // strips spaces/dashes and uppercases, same as EuPlateValidator does
        private string Normaliser(string regNummer)
        {
            return regNummer.Trim().Replace(" ", "").Replace("-", "").ToUpperInvariant();
        }

        private string NormaliserKode(string landekode)
        {
            return landekode.Trim().ToUpperInvariant();
        }
    }
}