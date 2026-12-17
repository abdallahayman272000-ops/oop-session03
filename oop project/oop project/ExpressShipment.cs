using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class ExpressShipment:Shipment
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
                if(value>=0)
                {
                    extraFee = value;
                }
            }

        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + extraFee;
            }
        }

        public ExpressShipment(string trackingCode,
    string description,
    decimal weight,
    decimal deliveryFee,
    DeliveryAddress destination,
    decimal extraFee):base(trackingCode,description,weight,deliveryFee,destination)
        {
            this.extraFee= extraFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extrafee {extraFee}");
        }


    }
}
