using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Driver dtest = new Driver("Nasim", "Niknasab", 20, "1234567890", 2, "0151021635", "09904157656");
            Console.WriteLine(dtest.ToString());  
            Car ctest = new Car("pride", "ب۱۰ب۱۲۳۸۸",1,"white");
            Console.WriteLine(ctest.ToString());
        }
    }
}
