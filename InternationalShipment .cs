using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal class InternationalShipment : Shipment, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public InternationalShipment(string trackingCode,string Description,decimal Weight,decimal DeliveryFee,DeliveryAddress Destination,string _destinationCountry,decimal customsFee)
            : base(trackingCode,Description,Weight,DeliveryFee,Destination)
        {
            destinationCountry = _destinationCountry;
            this.customsFee = customsFee;
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                destinationCountry = value;
            }
        }

        public  decimal CustomsFee
        {
            get { return customsFee; }

            set
            {
                if (value < 0)
                {
                    return;
                }

                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");

            Console.WriteLine($"Tracking Code : {TrackingCode}");

            ///Console.WriteLine($"Destination :  {Destination.GetFullAddress()}");

            Console.WriteLine( $"Destination Country: {DestinationCountry}");

            //Console.WriteLine($"Customs Fee: {CustomsFee} EGP");

            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP ");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {DestinationCountry}");
        }
        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} Has Been Delivered... ";
        //}

        public decimal CalcuateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
