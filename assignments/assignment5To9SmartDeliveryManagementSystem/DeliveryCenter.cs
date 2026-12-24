using assignment5_SmartDeliveryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal class DeliveryCenter
    {
        //مسؤول عن تخزين وإدارة الشحنات 
        public string centerName;
        private Shipment[]? shipments = new Shipment[20];

        //search shipment by it's index
        public  Shipment this[int index]
        {
            get
            { 
                if(index >=0 && index < shipments.Length)
                {
                   return    shipments[index];
                }
                return null;
               
            }
            set {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        //search shipment by trackingcode
        public Shipment this[string trackingCode]
        {
            get
            {
                for(int i =0;i<shipments.Length; i++)
                {
                    if (shipments[i] != null &&  shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
            set
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        shipments[i] = value;
                    }
                }
                
            }
        }


        //------------Methods-----------------
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (  shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(string  trackingCode)
        {
            if (this[trackingCode] != null)
            {
                this[trackingCode] = null;
                return true;
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("\n\n------All Shipments -----");
            for (int i=0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"Shipment {i + 1} Data are: ");
                    shipments[i].PrintShipment();
                }
              
            }
        }

        public void PrintTrackingStatuses()
        {

            //declare type : interface - fixed at compile time 
            foreach(ITrackable t in shipments)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
        public void  PrintInsurableCost()
        {

            //declare type : interface - fixed at compile time 
            foreach(IInsurable t in shipments)
            {
                Console.WriteLine(t.CalculateInsurance());
            }
        }
    }
}
