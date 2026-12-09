using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal class DeliveryCenter
    {
        public string centerName;
        private Shipment[] shipment = new Shipment[20];



        public  Shipment this[int index]
        {
            get => Shipment[index];
            set => Shipment[index] = value;
        }

    }
}
