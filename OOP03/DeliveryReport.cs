using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class DeliveryReport
    {
       public void PrintShipment(ITrackable
shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

       public void PrintInsurance(IInsurable
shipment)
        {
            Console.WriteLine($"insurance cost: {shipment.CalculateInsurance()}");
        }


    }
}
