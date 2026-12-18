using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal class ExpressShipment:Shipment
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
        public override decimal EstimatedCost => base.EstimatedCost+20;

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination ,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination) {
            ExtraFee = extraFee;
        
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee   : {ExtraFee} EGP");
        }
    }
}
