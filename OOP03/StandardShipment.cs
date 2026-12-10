using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class StandardShipment : Shipment ,ITrackable,IInsurable
    {



        public StandardShipment(
     string trackingCode,
     string description,
     double weight,
     double deliveryFee,
     DeliveryAddress destination
 ) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override double EstimatedCost
        {
            get
            {

                return Deliveryfee + (Weight * 5);

            }
        }

        public  double CalculateInsurance()
        {
            return EstimatedCost * 0.05;
          
        }

        public  string GetTrackingStatus()
        {
            return $"Shippment {TrackingCode} is ready.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("==========Standard shippment============");
            Console.WriteLine($"Tracking code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"deleviryfee: {Deliveryfee}");
            Console.WriteLine($"Destination {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

        }
    }
}