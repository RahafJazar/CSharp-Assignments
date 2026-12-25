using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; }
          = "Ready";
        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new ArgumentException("Invalid status");
            }

             

            TrackingStatus = newStatus;

            OnTrackingStatusChanged(  newStatus);
        }
        partial void OnTrackingStatusChanged (
          string newStatus)
        {
            Console.WriteLine(
                $"Tracking Status changed   to  : {newStatus}"
            );
        }
    }
}
