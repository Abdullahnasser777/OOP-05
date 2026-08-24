using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment) 
        {
            string type= shipment.GetType().Name.Replace("Shipment","").Trim();
            return $"{shipment.TrackingCode} |{type} | {shipment.Weight} KG | {shipment.GetTrackingStatus()} ";
        }
        public static bool IsDelivered(this Shipment shipment) => shipment.GetTrackingStatus() == "Delivered";
    }
}
