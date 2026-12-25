using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class ExpressShipment:Shipment,ITrackable,IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }


            }
        }

        //override the Estimated Cost
        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 8);

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination ,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination) {
            ExtraFee = extraFee;
            UpdateTrackingStatus("Out for Delivery");
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment ");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");  
            Console.WriteLine($"Extra Fee   : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP");
            Console.WriteLine($"----------------------------------------------------");
        }

        public string GetTrackingStatus()
        {

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
