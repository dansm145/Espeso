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
            decimal aktuelTimePris = HentAktuelTimePris();
            Login login = new Login();
            Console.WriteLine("Welcome to Espeso!");
            Console.WriteLine("Current kwh price: {0:F2}", aktuelTimePris);
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Login with a non-danish registration nr.");
            Console.WriteLine("3. Login as service personnel");
            Console.WriteLine("4. Exit");
            Console.Write("Please choose an option: ");
            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    login.LoginStart();
                    break;
                case "2":
                    login.LoginUD();
                    break;
                case "3":
                    login.LoginService();
                    break;
                case "4":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    OpstilMenu();
                    break;
            }
        }

        private decimal HentAktuelTimePris()
        {
            return new ElspotClient().
                GetCurrentPriceAsync().
                GetAwaiter().
                GetResult();
        }


    }
}
