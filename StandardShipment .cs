namespace OOP_05
{
    internal class StandardShipment : Shipment,IInsurable
    {
        public StandardShipment(
        string TrackingCode,
        string Description,
        decimal Weight,
        decimal DeliveryFee,
        DeliveryAddress Destination)
        : base(
            TrackingCode,
            Description,
            Weight,
            DeliveryFee,
            Destination)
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
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   :  {Description}");
            //Console.WriteLine($"Destination :  {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP ");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }
        public decimal CalcuateInsurance()
        {
            return (EstimatedCost * 0.05m);
        }
    }
}
