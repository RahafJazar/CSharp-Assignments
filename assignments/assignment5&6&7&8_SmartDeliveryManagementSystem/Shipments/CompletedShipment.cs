using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    sealed class CompletedShipment:Shipment
    {
        public CompletedShipment (string trackingCode) : base(trackingCode) { }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            Console.WriteLine($" Completed Shipment ");
            Console.WriteLine($"Tracking Code  : {TrackingCode}"); 
            Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP");
            Console.WriteLine($"----------------------------------------------------");
        }
    }
}
