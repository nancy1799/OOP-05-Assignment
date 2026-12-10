using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal  static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
           

            Console.WriteLine($"{shipment.GetType().Name.Replace("Shipment", "")} shipment printed successfully.");
        }
    }
}
