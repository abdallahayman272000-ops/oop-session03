using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,decimal weight,decimal deliveryFee, DeliveryAddress destination):base(trackingCode,description,weight,deliveryFee, destination)
        { 

        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost;
            }
       }
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
}
