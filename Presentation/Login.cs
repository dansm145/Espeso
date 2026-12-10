using Espeso.Models;
using Espeso.Services;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Espeso.Presentation
{
    public class Login
    {
        private const string StanderId = "SN-001";   // denne ladestanders ID
        private readonly BrugerRegistry registry = new BrugerRegistry();
        private readonly ServiceLog serviceLog = new ServiceLog();
        // login for danish registration numbers
        public string LoginStart()
        {
            Console.Clear();
            Console.WriteLine("Enter Registration Number:");
            // Always read reg.nr. as if caps lock was on.
            string regNumber = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (!EuPlateValidator.Validate(regNumber, "DK"))
            {
                Console.WriteLine("Registration number cannot be empty. The registration number must be 7 characters long. Please try again.");
                Console.ReadKey();
                return null;                    // fejl: intet reg.nr. tilbage
            }
            return LoginEllerOpret(regNumber, "DK");
        }
        // login for non-danish registration numbers
        public string LoginUD()
        {
            Console.Clear();
            Console.WriteLine("Enter your EU plate code (e.g. D, S, NL):");
            string countryCode = Console.ReadLine()?.Trim().ToUpperInvariant();
            Console.WriteLine("Enter registration number:");
            string regNumber = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (!EuPlateValidator.Validate(regNumber, countryCode))
            {
                Console.WriteLine("Invalid registration number for that country. Please try again.");
                Console.ReadKey();
                return null;
            }
            return LoginEllerOpret(regNumber, countryCode);
        }
        // shared: check brugere.json, register if unknown
        private string LoginEllerOpret(string regNumber, string countryCode)
        {
            Bruger bruger = registry.FindBruger(regNumber, countryCode);
            if (bruger == null)
            {
                Console.WriteLine("No user found with this registration number.");
                Console.Write("Register as a new user? (y/n): ");
                if (Console.ReadLine().Trim().ToLower() != "y")
                {
                    Console.WriteLine("Returning to main menu.");
                    Console.ReadKey();
                    return null;
                }
                OpretNyBruger(regNumber, countryCode);
                Console.WriteLine("Registration complete. You are now logged in.");
                return regNumber;
            }
            Console.WriteLine("Registration number accepted. Please enter your PIN.");
            string pin = Console.ReadLine();
            if (!registry.TjekPin(bruger, pin))
            {
                Console.WriteLine("Invalid PIN. Please try again.");
                Console.ReadKey();
                return null;
            }
            Console.WriteLine("Login successful.");
            return regNumber;
        }
        private void OpretNyBruger(string regNumber, string countryCode)
        {
            string pin;
            while (true)
            {
                Console.Write("Choose a PIN (4 digits): ");
                pin = Console.ReadLine();
                Console.Write("Confirm your PIN: ");
                string confirm = Console.ReadLine();
                if (pin.Length == 4 && pin == confirm)
                    break;
                Console.WriteLine("PIN must be 4 digits and match the confirmation. Please try again.");
            }

            // PIN hashes and salt are created inside the registry.
            registry.GemNyBruger(regNumber, countryCode, pin);
        }

        // login for service personnel - PIN læses (hashed) fra Data/ServicePersoner.json
        public bool LoginService()
        {
            string sti = Path.Combine(AppContext.BaseDirectory, "Data", "ServicePersoner.json");
            if (!File.Exists(sti))
            {
                Console.WriteLine("Service user file not found: " + sti);
                Console.ReadKey();
                return false;
            }
            string gemtHash;
            try
            {
                string json = File.ReadAllText(sti);
                gemtHash = JsonSerializer.Deserialize<string>(json) ?? "";
            }
            catch
            {
                Console.WriteLine("Could not read service user file (invalid JSON).");
                Console.ReadKey();
                return false;
            }
            Console.Clear();
            Console.WriteLine("Enter Service PIN:");
            string servicePin = Console.ReadLine()?.Trim() ?? "";
            if (HashPin(servicePin) != gemtHash)
            {
                Console.WriteLine("Invalid PIN. Please try again.");
                Console.ReadKey();
                return false;
            }
            bool loggedIn = true;
            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("---Service Personnel Menu---");
                Console.WriteLine("Hello service user");

                // 1) Hvornår er laderen sidst blevet servicet?
                DateTime? sidsteService = serviceLog.SidsteService(StanderId);
                Console.WriteLine(sidsteService.HasValue
                    ? string.Format("Last service on this charger: {0:dd-MM-yyyy HH:mm}", sidsteService.Value)
                    : "Last service on this charger: never performed");

                // 2) Hvor længe har laderen ladet i alt?
                TimeSpan total = TimeSpan.FromMinutes(serviceLog.SamletLadetidMinutter(StanderId));
                Console.WriteLine("Total charge time on this charger: {0} t {1:00} min {2:00} sec",
                    (int)total.TotalHours, total.Minutes, total.Seconds);
                Console.WriteLine();
                Console.WriteLine("1. Register visual inspection check");
                Console.WriteLine("2. Register service/repair");
                Console.WriteLine("3. Show service history (serviceLog.txt)");
                Console.WriteLine("4. Back to main menu (logout)");
                Console.Write("Please choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Comment on the inspection (optional): ");
                        string kommentar = Console.ReadLine();
                        serviceLog.LogVisuelKontrol(StanderId, "service", kommentar);
                        Console.WriteLine("Inspection check registered in serviceLog.txt.");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Write("Describe the service/repair: ");
                        string beskrivelse = Console.ReadLine();
                        serviceLog.LogService(StanderId, "service", beskrivelse);
                        Console.WriteLine("Service registered in serviceLog.txt.");
                        Console.ReadKey();
                        break;
                    case "3":
                        VisServiceHistorik();
                        break;
                    case "4":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
            return true;
        }
        private static string HashPin(string pin)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(pin));
            return Convert.ToHexString(bytes);
        }
        private void VisServiceHistorik()
        {
            Console.Clear();
            Console.WriteLine("---Service history for {0}---", StanderId);

            var historik = serviceLog.ServiceHistorik(StanderId);
            if (historik.Count == 0)
            {
                Console.WriteLine("(no services registered yet)");
            }
            else
            {
                foreach (var linje in historik)
                {
                    string typeTekst = linje.Type == ServiceLog.TypeVisuelKontrol
                        ? "Visual check" : "Service";
                    Console.WriteLine("{0:dd-MM-yyyy HH:mm} | {1} | by {2} | {3}",
                        linje.Tidspunkt, typeTekst, linje.Person, linje.Detaljer);
                }
            }
            Console.ReadKey();
        }
    }
}