using System;
using System.Collections.Generic;
using System.Text;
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
            ElspotClient elspotClient = new ElspotClient();
            decimal aktuelTimePris = HentAktuelTimePris();
            Console.WriteLine("Welcome to Espeso!");
            Console.WriteLine("Current kwh price: {0:F2}", aktuelTimePris);
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Login with a not danish registration nr.");
            Console.WriteLine("3. Exit");
            Console.Write("Please select an option: ");
            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    LoginAndet();
                    break;
                case "3":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    OpstilMenu();
                    break;
            }
        }
        private void Login()
        {
            Console.Clear();
            Console.WriteLine("Halløj ");


        }
        private void LoginAndet()
        {
            Console.WriteLine("Jeg Mangler");
        }

        private async Task<decimal> HentAktuelTimePris()
        {
            return new ElspotClient().
                GetCurrentPriceAsync().
                GetAwaiter().
                GetResult();
        }


    }
}
