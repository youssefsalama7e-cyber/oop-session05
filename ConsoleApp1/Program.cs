/*
Q1:
a) Both variables point to the same object in memory; only the reference is copied.
b) No, it only copies the reference to the existing object, so modifying one affects the other.
c) Copying a reference points to the same object, while copying an object creates a new separate instance in memory.

Q2:
a) Creates a new object and copies value types directly, but shares reference-type members.
b) Creates a new object along with new independent copies of all reference-type members.
c) They stay shared between the original and copied objects.
d) New independent copies are created for them in memory.
e) Copying a Shipment containing a DeliveryAddress, so changing the copied address does not affect the original.

Q3:
a) A static field belongs to the class and is shared by all objects, while an instance field belongs to each individual object.
b) A method belonging to the class called without an object; no, it cannot directly access instance members.
c) Initializes static members and runs automatically once before the first use of the class.
d) A class containing only static members; no, you cannot create an object from it.

Q4:
a) A static method that adds new methods to an existing type without modifying or inheriting from it.
b) The "this" keyword.
c) Inside a non-generic static class.
d) No, it can only access public members.

Q5:
a) A class whose definition is split across multiple files and combined by the compiler.
b) To organize large classes into smaller files and let multiple developers work on them together.
c) A method declared in one part of a partial class and optionally implemented in another part.
d) The compiler removes both the declaration and its calls without any errors.
*/








class Program
{
    static void Main()
    {
        DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

        Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
        DeliveryCenter center = new DeliveryCenter("Cairo Center");
        center.Driver = driver;

        DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
        DeliveryAddress addr2 = new DeliveryAddress("Giza", "Dokki St", 5);
        DeliveryAddress addr3 = new DeliveryAddress("Berlin", "Main St", 20);

        StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, addr1);
        ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr2, 30);
        InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, addr3, "Germany", 100);

        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        center.PrintAllShipments();

        DeliveryUtilities.PrintSystemTitle("Object Copying");
        Shipment assignedShipment = s1;
        Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(s1, assignedShipment)}");

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Shallow Copy");
        Shipment shallowCopy = s1.ShallowCopy();
        Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
        shallowCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, shallowCopy.Destination)}");

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Deep Copy");
        s1.Destination.City = "Cairo";
        Shipment deepCopy = s1.DeepCopy();
        Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
        deepCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, deepCopy.Destination)}");

        DeliveryUtilities.PrintSystemTitle("Tracking Status & Partial Method");
        s2.UpdateTrackingStatus("Out For Delivery");
        s3.UpdateTrackingStatus("Delivered");

        DeliveryUtilities.PrintSystemTitle("Extension Methods");
        Console.WriteLine(s1.GetSummary());
        Console.WriteLine(s2.GetSummary());
        Console.WriteLine(s3.GetSummary());
        Console.WriteLine($"SH001 Is Delivered : {s1.IsDelivered()}");
        Console.WriteLine($"SH003 Is Delivered : {s3.IsDelivered()}");

        DeliveryUtilities.PrintSystemTitle("Insurance");
        DeliveryReport report = new DeliveryReport();
        report.PrintInsurance(s1);
        report.PrintInsurance(s2);
        report.PrintInsurance(s3);
    }
}
