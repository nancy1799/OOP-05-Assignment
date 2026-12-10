using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class InternationalShipment:Shipment,ITrackable,IInsurable

    {

        #region properties
        public string DestinationCountry { get; set; }

        public decimal CustomsFee { get; set; }
        #endregion
        #region ctor
        public InternationalShipment(
    string trackingCode,
    string description,
    double weight,
    double deliveryFee,
    DeliveryAddress destination,
    string destinationCountry,
    decimal customsFee
) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
            {
                throw new ArgumentException("Destination country cannot be null or empty.");
            }
            if (customsFee < 0)
            {
                throw new ArgumentException("Customs fee cannot be negative.");
            }

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }
        #endregion


        public override double EstimatedCost
        {


            get
            {
                return Deliveryfee + (Weight * 5) +(double)CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=========International Shipment=========\n");

            Console.WriteLine($"Tracking code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"deleviryfee: {Deliveryfee}");
            Console.WriteLine($"Destination {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:C}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report:");
        }

        public  string GetTrackingStatus()
        {
            return $"Shipment{TrackingCode} has been delivered";
        }

        public  double CalculateInsurance()
        {
            return EstimatedCost * 0.12;

        }
    }
}
