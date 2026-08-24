using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        private int priorityLevel;
        private decimal priorityFee;

        public int PriorityLevel
        {
            get { return priorityLevel; }

            set
            {
                if (value < 1)
                {
                    return;
                }

                priorityLevel = value;
            }
        }

        public decimal PriorityFee
        {
            get { return priorityFee; }

            set
            {
                if (value < 0)
                {
                    return;
                }

                priorityFee = value;
            }
        }

        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee,
            int priorityLevel,
            decimal priorityFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
            PriorityLevel = priorityLevel;
            PriorityFee = priorityFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + PriorityFee;
            }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();

            Console.WriteLine(
                $"Priority Level: {PriorityLevel}");

            Console.WriteLine(
                $"Priority Fee: {PriorityFee} EGP");
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine(
                $"Priority Customs Report: {DestinationCountry}");
        }
    }
}
