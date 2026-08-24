using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal abstract partial class Shipment
    {
        private string trackingStatus = "Pending";
        public string GetTrackingStatus() => trackingStatus;

        public void UpdateTrackingStatus(string NewStatus)
        {
            if (string.IsNullOrWhiteSpace(NewStatus))
                return;
            trackingStatus = NewStatus;
            OnTrackingStatusChanged(NewStatus);
        }
        partial void OnTrackingStatusChanged(string NewStatus);
    }
}
