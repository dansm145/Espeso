using System;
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
                decimal aktuelTimePris = HentAktuelTimePris();
                Console.WriteLine("Welcome to Espeso!");
                Console.WriteLine("Current kwh price: {0:F2}", aktuelTimePris);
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

        private decimal HentAktuelTimePris()
        {
            return new ElspotClient()
                .GetCurrentPriceAsync()
                .GetAwaiter()
                .GetResult();
        }
    }
}