using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal static  class DeliveryUtilities
    {

        public static void PrintSeparator() {

            Console.WriteLine(
               "=========================================="
           );
        }
       public static   void PrintSystemTitle(string message) {
            PrintSeparator();
            Console.WriteLine(message);
            PrintSeparator();
        }
    }
}
