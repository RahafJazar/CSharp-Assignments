using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class InternationalShipment:Shipment,ITrackable,IInsurable
    {

        //private fields
        private string destinationCountry;
        private decimal customsFee;

        //public properties
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (  !string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    destinationCountry = "No Destination value ";
                }
            }


        } 
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }


            }
        }


        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 12);


        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee ,string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            UpdateTrackingStatus("Delivered");
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"International  Shipment  ");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Destination Country   : {DestinationCountry} ");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP");
            Console.WriteLine($"----------------------------------------------------");
        }


        public virtual void GenerateCustomReport()
        {
            Console.WriteLine("Custom Report");
        }

        public string GetTrackingStatus()
        {


            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
