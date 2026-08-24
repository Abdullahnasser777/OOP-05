using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode)
        : base(trackingCode)
        {
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public override void PrintShipment() 
        {
            Console.WriteLine($"Completed Shipment : { TrackingCode}");
        }
    }
}
