using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {

            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.GetType().Name} Insurance {shipment.CalculateInsurance()} EGP"  );
        }
    }
}
