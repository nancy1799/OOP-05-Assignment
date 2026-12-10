using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class ExpressShipment :Shipment,ITrackable,IInsurable

    {
        #region fields
        private decimal extraFee;
#endregion


        #region property

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        #endregion

        #region ctor
        public ExpressShipment(
         string trackingCode,
         string description,
         double weight,
         double deliveryFee,
         DeliveryAddress destination,
         decimal extraFee
     ) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        #endregion 

        public override double EstimatedCost
        {
            get
            {
                 return Deliveryfee + (Weight * 5) + (double)ExtraFee;

            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=========Express shipment=========\n");
            Console.WriteLine($"Tracking code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"deleviryfee: {Deliveryfee}");
            Console.WriteLine($"Destination {Destination.GetFullAddress()}");
            Console.WriteLine($"Extra Fee: {ExtraFee:C}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public  string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is out for delivery";
        }
        public  double CalculateInsurance()
        {
            return EstimatedCost * 0.08;

        }
    }
}
