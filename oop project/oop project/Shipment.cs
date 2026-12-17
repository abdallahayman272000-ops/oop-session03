using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class Shipment
    {
        public Shipment()
        {

        }
       private string trackingCode;
       private string Description;
       private decimal weight;
       private decimal DeliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
        }
        public string description
        {
            get
            {
                return  Description;
                ;
            }
           set
            {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    Description = value.Trim();
                }

            }
        }
        public decimal Weight
        {
            get
            {
                return  weight;
                
            }
            set
            {
                if(value>0)
                {
                    weight =  value;
                }

            }
        }
        public decimal deliveryFee
        {
            get
            {
                return DeliveryFee;
                
            }
            set
            {
                if(value > 0)
                {
                    DeliveryFee =  value;
                }

            }
        }


        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (weight * 5);
            }
                
        }

        public Shipment(string tracingcode)
        {
            if (!string.IsNullOrWhiteSpace(tracingcode))
            {
                trackingCode = tracingcode;
            }
            else
            {
                Console.WriteLine("please enter a valid tracking code");
            }
            Description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unkownn", "Unkownn",0);
        }

        public Shipment(string trackcode,string description,decimal Weight,decimal deliveryfee, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackcode))
            {
                trackingCode = trackcode;
            }
            else
            {
                Console.WriteLine("please enter a valid tracking code");
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                Description = description;
            }
            else
            {
                Console.WriteLine("please enter a valid description");
            }
            Destination = destination;
            if(Weight>0)
            {
                weight = Weight;
            }
            else
            {
                Console.WriteLine("weught cannot be 0 or negative");    
            }
            if(deliveryFee > 0)
            {
                DeliveryFee = deliveryFee;
            }
            else
            {
                Console.WriteLine("DeliveryFee cannot be 0 or negative");    
            }
        }

        public void UpdateDeliveryFee(decimal newfee)
        {
            if(newfee>0)
            {
                DeliveryFee = newfee;
            }
            else
            {
                return;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"trackingcode{TrackingCode} description{Description} weight{weight} deliveryfee{DeliveryFee} destination{Destination.GetFullAddress()} and EstimatedCost is{EstimatedCost}");
        }
        public decimal UpdateWeight(decimal newweight)//وزن الشحنه الجديد 
        {
            if(newweight>0)
            weight = newweight;

            return weight;
        }

        public decimal UpdateWeight(decimal newweight,decimal packing)
        {
            if(newweight>0 && packing>0)

            weight = newweight + packing;
            return weight;
        }
    }   
}
