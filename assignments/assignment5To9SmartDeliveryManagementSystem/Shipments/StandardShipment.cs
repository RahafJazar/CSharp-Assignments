using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class StandardShipment:Shipment, ITrackable,IInsurable
    {

        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight,deliveryFee ,destination)  {

            UpdateTrackingStatus("Ready");
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public override void PrintShipment()

        {
            Console.WriteLine($" Standard Shipment ");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}"); 
            Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP");
            Console.WriteLine($"----------------------------------------------------");

        }

    }
}
