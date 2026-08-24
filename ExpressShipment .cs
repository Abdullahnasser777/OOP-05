using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal class ExpressShipment : Shipment, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                {
                    return;
                }

                extraFee = value;
            }
        }

        public ExpressShipment(
            string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
            public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            ///Console.WriteLine($"Destination :  {Destination.GetFullAddress()}");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP ");
        }
        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Out For Delivery... ";
        //}
        public decimal CalcuateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

}
