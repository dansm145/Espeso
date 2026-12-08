using Espeso.Models;
using Espeso.Services;
using System;

namespace Espeso.Presentation
{
    public class Login
    {
        private const string ServiceUser = "daniel";
        private const string ServicePin = "1234";

        private readonly BrugerRegistry registry = new BrugerRegistry();

        // login for danish registration numbers
        public string LoginStart()
        {
            Console.Clear();
            Console.WriteLine("Enter Registration Number:");
            string regNumber = Console.ReadLine();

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
            string countryCode = Console.ReadLine();

            Console.WriteLine("Enter registration number:");
            string regNumber = Console.ReadLine();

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

            if (pin != bruger.Pin)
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

            registry.GemBruger(new Bruger
            {
                RegNummer = regNumber.Trim().ToUpperInvariant(),
                Landekode = countryCode.Trim().ToUpperInvariant(),
                Pin = pin
            });
        }

        // login for service personnel 
        public bool LoginService()
        {
            Console.Clear();
            Console.WriteLine("Enter User Name:");
            string userName = Console.ReadLine();
            Console.WriteLine("Enter User PIN:");
            string userPin = Console.ReadLine();

            if (userName != ServiceUser || userPin != ServicePin)
            {
                Console.WriteLine("Invalid username or PIN. Please try again.");
                Console.ReadKey();
                return false;
            }

            bool loggedIn = true;
            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("---Service Personnel Menu---");
                Console.WriteLine("Hello {0}", userName);
                Console.WriteLine("1. Back to main menu (logout)");
                Console.Write("Please choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
            return true;
        }
    }
}