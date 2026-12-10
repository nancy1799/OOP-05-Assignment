using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal  abstract partial class Shipment 

    {
        #region fields
        private static int TotalShipmentsCreated ;
        private string trackingCode;

        private string description;
        private double weight;

        private double deleviryfee;
        #endregion

        #region ctor
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");


        }
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "unknwon";
            Weight = 1;
            Deliveryfee = 50;
            Destination = new DeliveryAddress("sohag", "12st", 12);
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = "";
            this.description = "Unknown";
            this.weight = 1;
            this.deleviryfee = 50;


            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            Deliveryfee = deliveryFee;
            Destination = destination;

            TotalShipmentsCreated++;

        }


        #endregion

        #region properties
        public DeliveryAddress Destination { get; set; }


        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }

            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value; ;
                }

            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }

            }
        }

        public double Deliveryfee
        {
            get
            {
                return deleviryfee;
            }
            private set
            {
                if (value > 0)
                {
                    deleviryfee = value;
                }

            }
        }

        public abstract double EstimatedCost { get; }

        



        #endregion


        #region methods

        public abstract void PrintShipment();
       

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                Deliveryfee = (double)newFee;
            }
        }

        public void Updateweight(double weight)
        {
            if (weight > 0)
            {
                Weight = weight;
            }

        }
        public void Updateweight(double weight, decimal extrapacking)
        {
            if(weight>=0 && extrapacking >= 0)
            {
                Weight = weight + (double)extrapacking;
            }


        }
       
        

      public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }


        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                Destination.city,
                Destination.street,
                Destination.BuildingNumber
            );

            return copy;
        }


       public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;

        }


        #endregion

    }
}
