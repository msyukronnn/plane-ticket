using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    public class Program
    {
        static void Main(string[] args)
        {
            //PlaneTicket ticket1 = new PlaneTicket("JOGJA", "PKU", 100, "USD");
            //PlaneTicket ticket2 = new PlaneTicket("Jakarta", "PKU", 750000, "IDR");

            //ticket1.Ticket1();
            //ticket2.Ticket2();
            PlaneTicket ticket1 = new PlaneTicket();
            PlaneTicket ticket2 = new PlaneTicket();

            ticket1.Origin = "JOGJA";
            ticket1.Destination = "PKU";
            ticket1.Cost = 100;
            ticket1.Currency = "USD";

            ticket2.Origin = "JKT";
            ticket2.Destination = "PKU";
            ticket2.Cost = 750000;
            ticket2.Currency = "IDR";

            ticket1.PrintSummary();
            ticket2.PrintSummary();

            //Console.WriteLine("Origin: {0}", ticket1.Origin);
            //Console.WriteLine("Destination: {0}", ticket1.Destination);
            //Console.WriteLine("Cost: {0} ({1})", ticket1.Cost, ticket1.Currency);
            //Console.WriteLine("Convert to Rupiah: Rp{0}", ticket1.Cost * 15000);

            //Console.WriteLine("\nOrigin: {0}", ticket2.Origin);
            //Console.WriteLine("Destination: {0}", ticket2.Destination);
            //Console.WriteLine("Cost: {0} ({1})", ticket2.Cost, ticket2.Currency);
            //Console.WriteLine("Convert to Dollar: ${0}", ticket2.Cost / 15000);
        }
    }
}
