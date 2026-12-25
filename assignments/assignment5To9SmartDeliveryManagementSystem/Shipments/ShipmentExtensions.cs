using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem.Shipments
{
    internal static  class ShipmentExtensions
    {
         public static string  GetSummary(this Shipment shipment) {
            return $"{shipment.TrackingCode} | {shipment.GetType().Name} | {shipment.Weight} KG | {((ITrackable)shipment).GetTrackingStatus()}";
        }

      public  static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
}
