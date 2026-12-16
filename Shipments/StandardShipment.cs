using Assignment2;

namespace AssignmentS004OOP.Shipments
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {


        }
        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5);


        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");

            Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {this.EstimatedCost}");


        }
    }
}
