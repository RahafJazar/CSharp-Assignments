using System;
using System.Collections.Generic;
using System.Text;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal abstract class Shipment
    {
		//1.Private fields
		private string? trackingCode;
        private string? description;
        private double  weight;
	    private decimal  deliveryFee;
	    private DeliveryAddress  destination;

	
 

        //2.Public Parameters 

        //Read-only from outside 
        public string TrackingCode
		{
			get { return trackingCode; }
			private set { 
			
			if(  !string.IsNullOrWhiteSpace(value))
				{
					trackingCode = value;
				}
                else
                {
                    trackingCode = "No tracking value ";
                }
            }
			
		}
	
		//Read/Write With Validation
		public string Description
		{
			get { return description; }
			set { 
			
			if(!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
				{
                    description = value;
				}
                else
                {
                    description = "No Description value ";
                }
            }
			
		}

        //Read/Write With Validation
        public double Weight
		{
			get { return weight; }
			set {
				if (value > 0)
				{
					weight = value;
                }
				
            }
			
		}

	 

		//overloading
		public void UpdateWeight(double weight)
		{
			Weight = weight;
		}
		public void UpdateWeight(double weight ,double extraPacking)
		{
			Weight = weight+ extraPacking;
		}
        //Read-only from outside 
        public decimal DeliveryFee
        {
			get { return deliveryFee; }
			 private  set {
				if (value > 0)
				{
                    deliveryFee = value;
                }
				
            }
			
		}


		//Read/Write
		public DeliveryAddress Destination { get; set; }
		//Computed Property

		//each shipment type calculates it's own estimated cost
		public abstract decimal EstimatedCost { get;  }
		//{
		//	get => DeliveryFee + ((decimal)Weight * 5);
		//}


		//3.Overloading Constructor 
		public Shipment(string trackingCode )
		{
			if (string.IsNullOrWhiteSpace(trackingCode))
			{
				throw new ArgumentException("Invalid tracking code");
			}
			TrackingCode = trackingCode;
			Description = "Unkown";
			Weight = 1;
			DeliveryFee = 50;
			Destination = new DeliveryAddress("Unkown", "Uknown", 0);
		}
		public Shipment(string trackingCode ,string description , double weight,  decimal deliveryFee,DeliveryAddress destination )
		{
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Invalid tracking code");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Invalid description ");
            }
            if (weight <=0)
            {
                throw new ArgumentException("Invalid  weight");
            }
            if (deliveryFee <=0)
            {
                throw new ArgumentException("Invalid  DeliveryFee");
            }
			 
            TrackingCode = trackingCode;
			Description = description;
			Weight =weight;
			DeliveryFee = deliveryFee;
			Destination = destination;
		}



		//4.UpdateDelivery
		public void UpdateDeliveryFee(decimal newFee)
		{
			if(newFee > 0)
			{
				DeliveryFee = newFee;
			}
		}


        //each shipment type calculates prints  it's own  info
        public abstract void PrintShipment();
        //{
        //    Console.WriteLine($"========== {this.GetType().Name} Details ==========");
        //    Console.WriteLine($"Tracking Code  : {TrackingCode}");
        //    Console.WriteLine($"Description    : {Description}");
        //    Console.WriteLine($"Weight         : {Weight}");
        //    Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP"  );
        //    Console.WriteLine($"Estimated Cost : {EstimatedCost}  EGP");
        //    Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            
        //}


    }
}
