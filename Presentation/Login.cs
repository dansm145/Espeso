using Espeso.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Presentation
{
    public class Login
    {
        //login for danish registration numbers
        public void LoginStart()
        {
            Console.Clear();
            Console.WriteLine("Enter Registration Number:");
            string regNumber = Console.ReadLine();

            if (!EuPlateValidator.Validate(regNumber, "DK"))
            {
                Console.WriteLine("Registration number cannot be empty. The registration number must be 7 characters long. Please try again.");
                LoginStart();
                return;
            }

            Console.WriteLine("Registration number accepted. Please enter your PIN.");
            // TODO: validate the PIN instead of just reading it
            Console.ReadLine();
        }
        //login for non-danish registration numbers
        public void LoginUD()
        {
            Console.Clear();
            Console.WriteLine("Enter your EU plate code (e.g. D, S, NL):");
            string countryCode = Console.ReadLine();

            Console.WriteLine("Enter registration number:");
            string regNumber = Console.ReadLine();

            if (!EuPlateValidator.Validate(regNumber, countryCode))
            {
                Console.WriteLine("Invalid registration number for that country. Please try again.");
                LoginUD();
                return;
            }

            Console.WriteLine("Registration number accepted. Please enter your PIN.");
            Console.ReadLine();
        }
    }
}
