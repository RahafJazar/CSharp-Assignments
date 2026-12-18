using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    sealed class CompletedShipment:Shipment
    {
        public CompletedShipment (string trackingCode) : base(trackingCode) { }

    }
}
