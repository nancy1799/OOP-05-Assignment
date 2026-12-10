using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        public Driver Driver { get; set; }
        private Shipment[] shipments;


        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        #region indexers

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else
                {
                    return default;
                }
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

        #endregion

        #region methods

        public bool AddShipment(Shipment shipment)
        {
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
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
          foreach(Shipment shipment in shipments)
            {
                if(shipment != null)
                {
                    shipment.PrintShipment();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach(Shipment shipment in shipments)
                
            {
                if(shipment != null)
                {
                    ITrackable trackable = (ITrackable)shipment;
                    Console.WriteLine(trackable.GetTrackingStatus());

                }
                
            }
        }

        public void PrintInsuranceCost()
        {
            DeliveryReport report = new DeliveryReport();

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    report.PrintInsurance((IInsurable)shipment);
                }
            }
        }

        #endregion
    }
}
