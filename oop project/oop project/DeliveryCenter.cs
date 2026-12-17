using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            shipments = new Shipment[20];
            CenterName = centerName;
        }
        public DeliveryCenter()
        {

        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingcode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];//delete datastructure
                    }

                    shipments[shipments.Length - 1] = null;//هنا علشان انا عملت right shift 
                    //ممكن معملش لو كان اخر عنصر هوا للي اتخذف بدوب كنت هخليه هوا ب null

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)//اتاكد الاول لو عندي بيانات متخزنه هنا اطبعها
                {
                    shipments[i].PrintShipment();
                }
            }
        }
        public Driver Driver { get; set; }
    }
}