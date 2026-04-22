using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    public class PlaneTicket
    {
        //public string Origin { get; set; }
        //public string Destination { get; set; }
        //public int Cost { get; set; }
        //public string Currency { get; set; }

        //public PlaneTicket(string origin, string destination, int cost, string currency)
        //{
        //    Origin = origin;
        //    Destination = destination;
        //    Cost = cost;
        //    Currency = currency;
        //}

        //public void Ticket1()
        //{
        //    Console.WriteLine("Origin: {0}", Origin);
        //    Console.WriteLine("Destination: {0}", Destination);
        //    Console.WriteLine("Cost: {0} ({1})", Cost, Currency);
        //    Console.WriteLine("Convert to Rupiah: Rp{0}", Cost * 15000);
        //}

        //public void Ticket2()
        //{
        //    Console.WriteLine("\nOrigin: {0}", Origin);
        //    Console.WriteLine("Destination: {0}", Destination);
        //    Console.WriteLine("Cost: {0} ({1})", Cost, Currency);
        //    Console.WriteLine("Convert to Dollar: ${0}", Cost / 15000);
        //}
        private string __origin;
        private string __destination;
        private int __cost;
        private string __currency;

        public string Origin
        {
            get
            {
                return __origin;
            }
            set
            {
                __origin = value;
            }
        }

        public string Destination
        {
            get
            {
                return __destination;
            }
            set
            {
                __destination = value;
            }
        }

        public int Cost
        {
            get
            {
                return __cost;
            }
            set
            {
                __cost = value;
            }
        }

        public string Currency
        {
            get
            {
                return __currency;
            }
            set
            {
                __currency = value;
            }
        }

        public void PrintSummary()
        {
            Console.WriteLine("Origin: {0}", Origin);
            Console.WriteLine("Destination: {0}", Destination);
            Console.WriteLine("Cost: {0} ({1})", Cost, Currency);
            if (Currency == "USD")
            {
                Console.WriteLine("Convert to IDR: Rp{0}\n", Cost * 15000);
            }
            if (Currency == "IDR")
            {
                Console.WriteLine("Convert to USD: ${0}", Cost / 15000);
            }
        }
    }
}
