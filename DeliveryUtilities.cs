using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal static class DeliveryUtilities
    {
        public static void PrintSeparator() 
        {
            Console.WriteLine("====================================");
        }
        public static void PrintSystemTitle(string title) 
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }
}
