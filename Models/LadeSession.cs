using Espeso.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Espeso.Models
{
    public class LadeSession
    {
        private readonly Stopwatch _timer = new Stopwatch();
        private DateTime _startTid;

        public void StartLadeSession(decimal prisPerKwh, string regNummer)
        {
            Console.Clear();
            Console.CursorVisible = false;

            _startTid = DateTime.Now;
            _timer.Restart();
            LogService.AppendTilBruger(regNummer, $"START: {_startTid:yyyy-MM-dd HH:mm:ss}");

            while (!Console.KeyAvailable)
            {
                decimal kwh = (decimal)_timer.Elapsed.TotalHours;
                decimal pris = kwh * prisPerKwh;

                Console.SetCursorPosition(0, 0);
                Console.WriteLine($"Lade session for {regNummer}. Tryk en tast for at stoppe.");
                Console.WriteLine();
                Console.WriteLine($"Lade tid:   {_timer.Elapsed:hh\\:mm\\:ss}");
                Console.WriteLine($"Energi:     {kwh:F3} kWh");
                Console.WriteLine($"Pris:      {pris:F2} DKK");

                Thread.Sleep(250);
            }

            Console.ReadKey(true);
            Console.CursorVisible = true;
            StopLadeSession(prisPerKwh, regNummer);
        }

        public void StopLadeSession(decimal prisPerKwh, string regNummer)
        {
            _timer.Stop();
            DateTime stopTid = DateTime.Now;

            decimal kwh = (decimal)_timer.Elapsed.TotalHours;
            decimal pris = kwh * prisPerKwh;

            LogService.AppendTilBruger(regNummer,
                $"STOP:  {stopTid:yyyy-MM-dd HH:mm:ss} | " +
                $"Lade tid: {_timer.Elapsed:hh\\:mm\\:ss} | " +
                $"Energi: {kwh:F3} kWh | Pris: {pris:F2} DKK");

            Console.Clear();
            Console.WriteLine("=== Lade session afsluttet ===");
            Console.WriteLine();
            Console.WriteLine($"Reg.nr.:     {regNummer}");
            Console.WriteLine($"Lade tid:    {_timer.Elapsed:hh\\:mm\\:ss}");
            Console.WriteLine($"Energi:      {kwh:F3} kWh");
            Console.WriteLine($"Pris:       {pris:F2} DKK");
            Console.WriteLine();
            Console.WriteLine("Tryk en tast for at vende tilbage til menuen.");
            Console.ReadKey();
        }
    }
}
