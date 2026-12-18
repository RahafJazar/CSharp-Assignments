using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination, customsFee, destinationCountry)
        {
        }
        public sealed override void GenerateCustomReport()
        {
            Console.WriteLine("Priority custom report");
        }
    }
}
