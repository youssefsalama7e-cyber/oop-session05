public sealed class CompletedShipment : Shipment
{
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Completed Shipment: {TrackingCode} - {Description}");
    }

    public override string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Completed.";
    }

    public override decimal CalculateInsurance()
    {
        return 0;
    }
}
