using System;
using System.Collections.Generic;
using System.Linq;
using Espeso.Models;
using Espeso.Services;

namespace Espeso.Presentation
{
    public class Menu
    {
        public Menu()
        {
        }

        public void OpstilMenu()
        {
            Login login = new Login();
            LadeSession ladeSession = new LadeSession();

            while (true)
            {
                Console.Clear();

                // Hent alle priser i ÉN kald (sidste 3 timer + kommende 14 timer).
                List<PriceRecord> alleTimer = new List<PriceRecord>();
                try
                {
                    alleTimer = new ElspotClient()
                        .GetHourlyPricesAsync()
                        .GetAwaiter()
                        .GetResult();
                }
                catch
                {
                    // Prices unavailable: show menu anyway.
                }

                decimal aktuelTimePris = HentAktuelTimePris(alleTimer);
                List<PriceRecord> kommendeTimer = HentKommendeTimer(alleTimer);

                Console.WriteLine("Welcome to Espeso!");
                Console.WriteLine("Current kwh price: {0:F2}", aktuelTimePris);
                Console.WriteLine();
                Console.WriteLine("Prices for the next 12 hours (DKK/kWh):");

                if (kommendeTimer.Count == 0)
                {
                    Console.WriteLine("  (prices unavailable right now)");
                }

                var dkZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");
                foreach (PriceRecord p in kommendeTimer)
                {
                    DateTime lokal = TimeZoneInfo.ConvertTimeFromUtc(p.TimeUtc, dkZone);
                    Console.WriteLine("  {0:HH:mm} - {1:F4} kr/kWh", lokal, p.PricePerKwhDkk);
                }

                Console.WriteLine();
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Login with a non-danish registration nr.");
                Console.WriteLine("3. Login as service personnel");
                Console.WriteLine("4. Exit");
                Console.Write("Please choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        string regDk = login.LoginStart();
                        if (regDk != null)
                            ladeSession.StartLadeSession(aktuelTimePris, regDk);
                        break;
                    case "2":
                        string regEu = login.LoginUD();
                        if (regEu != null)
                            ladeSession.StartLadeSession(aktuelTimePris, regEu);
                        break;
                    case "3":
                        login.LoginService();
                        break;
                    case "4":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private decimal HentAktuelTimePris(List<PriceRecord> alleTimer)
        {
            // Første post der er nu eller tidligere = den aktuelle timepris.
            PriceRecord? aktuel = alleTimer
                .Where(p => p.TimeUtc <= DateTime.UtcNow)
                .OrderByDescending(p => p.TimeUtc)
                .FirstOrDefault();

            return aktuel?.PricePerKwhDkk ?? 0m;
        }

        private List<PriceRecord> HentKommendeTimer(List<PriceRecord> alleTimer)
        {
            return alleTimer
                .Where(p => p.TimeUtc > DateTime.UtcNow)
                .OrderBy(p => p.TimeUtc)
                .Take(12)
                .ToList();
        }
    }
}