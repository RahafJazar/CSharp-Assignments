using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class StandardShipment:Shipment
    {

        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight,deliveryFee ,destination)  {  }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

        public override void PrintShipment()

        {
            Console.WriteLine($"========== Standard Shipment  ==========");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}"); 
            Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP"); 

        }

    }
}
