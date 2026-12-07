using Espeso.Models;
using System;

namespace Espeso.Presentation
{
    public class Login
    {
        private const string KundePin = "1234";      // test-PIN til kunder
        private const string ServiceUser = "daniel";
        private const string ServicePin = "1234";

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

            Console.WriteLine("Registration number accepted. Please enter your PIN.");
            string pin = Console.ReadLine();

            if (pin != KundePin)
            {
                Console.WriteLine("Invalid PIN. Please try again.");
                Console.ReadKey();
                return null;                    // fejl: intet reg.nr. tilbage
            }

            Console.WriteLine("Login successful.");
            return regNumber;                   // succes: giv reg.nummeret tilbage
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

            Console.WriteLine("Registration number accepted. Please enter your PIN.");
            string pin = Console.ReadLine();

            if (pin != KundePin)
            {
                Console.WriteLine("Invalid PIN. Please try again.");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine("Login successful.");
            return regNumber;                   // succes: giv reg.nummeret tilbage
        }

        // login for service personnel (uændret)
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