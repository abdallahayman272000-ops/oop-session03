using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class InternationalShipment:Shipment
    {
		private string destinationCountry;

		public string DestinationCountry
        {
			get { return destinationCountry; }


			set 
			{
				if(!string.IsNullOrWhiteSpace(value))
				destinationCountry = value; 
			}
		}

		private decimal customsFee;

		public decimal CustomsFee
        {
			get { return customsFee; }


			set { 
				if(value>=0)
				customsFee = value; }
		}

        public override decimal EstimatedCost
		{
			get
			{
				return base.EstimatedCost + CustomsFee;
			}
		}
        public InternationalShipment(string trackingCode,
string description,
decimal weight,
decimal deliveryFee,
DeliveryAddress destination,
string destinationCountry,decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
			Console.WriteLine($"destinationCountry {destinationCountry} customsFee {customsFee}");
        }


    }
}
