public abstract partial class Shipment : ITrackable, IInsurable
{
    public static int TotalShipmentsCreated;

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public abstract decimal EstimatedCost { get; }

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress();
        TotalShipmentsCreated++;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
        TotalShipmentsCreated++;
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    public Shipment CopyShipment()
    {
        return ShallowCopy();
    }

    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        if (Destination != null)
        {
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
        }
        return copy;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight + extraPackingWeight > 0)
            Weight = newWeight + extraPackingWeight;
    }

    public abstract void PrintShipment();
    public abstract decimal CalculateInsurance();

    partial void OnTrackingStatusChanged(string newStatus);
}