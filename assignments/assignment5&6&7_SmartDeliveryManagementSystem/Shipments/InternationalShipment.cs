using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class InternationalShipment:Shipment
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


        public override decimal EstimatedCost => base.EstimatedCost+customsFee;


        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee ,string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country   : {DestinationCountry} ");
            Console.WriteLine($"CustomsFee   : {CustomsFee} ");
        }


        public virtual void GenerateCustomReport()
        {
            Console.WriteLine("Custom Report");
        }
    }
}
