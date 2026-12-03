using System;
using System.Collections.Generic;
using System.Text;

namespace Espeso.Models
{
    public class ChargeHandler
    {
        private DateTime startTime;

        public ChargeHandler()
        { 
        
        }

        public void StartCharge()
        {
            startTime = DateTime.Now;
            Console.WriteLine("Charging started at: " + startTime);
        }

    }
}
