using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal abstract partial class Shipment
    {
        #region Tracking

        private string trackingStatus = "Pending";

        public virtual string GetTrackingStatus()
        {
            return trackingStatus;
        }
        partial  void OnTrackingStatusChanged(string newStatus);

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                trackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }


        #endregion

    }
}
