using System;

/* ============================================================================
   PART 01 - THEORETICAL QUESTIONS & ANSWERS
   ============================================================================

   Q1: Object Copying
   a) What happens when you assign one object variable to another object variable?
      - The reference (memory address in the Heap) is copied, not the actual object.
        Both variables point to the exact same object in memory.

   b) Does assigning one object to another create a new object? Explain.
      - No. It only copies the reference/pointer to the existing object on the Heap.
        Any modification made through one variable will affect the other.

   c) What is the difference between copying an object and copying its reference?
      - Copying a reference creates another pointer to the same memory location.
      - Copying an object allocates a new, independent object in memory (either
        partially in a shallow copy or completely in a deep copy).

   ----------------------------------------------------------------------------

   Q2: Shallow Copy vs Deep Copy
   a) What is a Shallow Copy?
      - A copy that creates a new object and copies all field values as-is.
        Value types are duplicated, while reference-type fields copy only their references.

   b) What is a Deep Copy?
      - A copy that creates a new object AND recursively creates new independent copies
        of all reference-type objects inside it.

   c) What happens to reference-type members when a Shallow Copy is created?
      - Both the original and copied objects still reference the exact same inner object
        in memory.

   d) What happens to reference-type members when a Deep Copy is created?
      - New independent instances are created for each reference-type member, so changing
        one does not affect the other.

   e) Give one situation where Deep Copy would be safer than Shallow Copy.
      - When cloning a Shipment that holds a mutable DeliveryAddress object and you need
        to update the copied shipment's address without accidentally changing the original
        shipment's address.

   ----------------------------------------------------------------------------

   Q3: Static Members
   a) What is a static field, and how is it different from an instance field?
      - A static field belongs to the class itself and is shared across all instances
        (one copy in memory). An instance field belongs to each individual object.

   b) What is a static method? Can a static method directly access instance members?
      - A static method belongs to the class and can be called without creating an object.
      - No, it cannot directly access instance members because it has no 'this' reference.

   c) What is a static constructor, and when is it executed?
      - A parameterless constructor used to initialize static members. It runs automatically
        once before the first use of the class (first instance created or first static
        member accessed) and cannot be called manually.

   d) What is a static class? Can you create an object from a static class?
      - A class declared with 'static' that can only contain static members and cannot
        be inherited. No, you cannot instantiate it using 'new'.

   ----------------------------------------------------------------------------

   Q4: Extension Methods
   a) What is an Extension Method?
      - A static method that adds new functionality to an existing type without modifying
        its source code, recompiling, or inheriting from it.

   b) What keyword must be used in the first parameter of an extension method?
      - The 'this' keyword before the extended type (e.g., this Shipment shipment).

   c) Where must an extension method be declared?
      - Inside a top-level, non-generic static class.

   d) Can an extension method access private members of the class it extends?
      - No, it can only access public/accessible members of that class.

   ----------------------------------------------------------------------------

   Q5: Partial Classes and Partial Methods
   a) What is a Partial Class?
      - A class whose definition is split across two or more source files using the
        'partial' keyword, which the compiler merges into a single class at compile time.

   b) Why would a developer split one class into multiple files?
      - To separate concerns and organize large classes cleanly (e.g., core properties
        vs. tracking logic), allow multiple developers to work concurrently, or separate
        auto-generated code from custom code.

   c) What is a Partial Method?
      - A method declared in one part of a partial class/struct and optionally implemented
        in another part of the same type.

   d) What happens if a declared partial method has no implementation?
      - The compiler removes both the method declaration and all calls to it at compile
        time with zero runtime overhead and no compilation error.
   ============================================================================ */

namespace SmartDeliverySystem
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city, string street = "Main Street")
        {
            City = city;
            Street = street;
        }

        public DeliveryAddress Clone()
        {
            return new DeliveryAddress(City, Street);
        }
    }

    // Part 1 of Partial Shipment Class (Main properties, constructor, cost, printing, copying, static members)
    public partial class Shipment
    {
        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string TrackingCode { get; set; }
        public string ShipmentType { get; set; }
        public double Weight { get; set; }
        public DeliveryAddress DeliveryAddress { get; set; }

        public virtual double EstimatedCost => Weight * 10.0;

        public Shipment(string trackingCode, string shipmentType, double weight, DeliveryAddress deliveryAddress, string initialStatus = "In Transit")
        {
            TrackingCode = trackingCode;
            ShipmentType = shipmentType;
            Weight = weight;
            DeliveryAddress = deliveryAddress;
            TrackingStatus = initialStatus;

            TotalShipmentsCreated++;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking: {TrackingCode} | Type: {ShipmentType} | Weight: {Weight} KG | City: {DeliveryAddress?.City} | Status: {TrackingStatus}");
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment cloned = (Shipment)this.MemberwiseClone();
            cloned.DeliveryAddress = this.DeliveryAddress?.Clone();
            return cloned;
        }
    }

    // Part 2 of Partial Shipment Class (Tracking status & Partial Method)
    public partial class Shipment
    {
        public string TrackingStatus { get; set; }

        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("===");
        }

        public static void PrintSystemTitle()
        {
            Console.WriteLine("Delivery Center");
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return string.Empty;

            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Smart Delivery Management System");

            Console.WriteLine("Creating Shipments..");
            var s1 = new Shipment("SH001", "Standard", 3, new DeliveryAddress("Cairo"), "In Transit");
            Console.WriteLine("Standard Shipment Created");

            var s2 = new Shipment("SH002", "Express", 2, new DeliveryAddress("Alexandria"), "Out For Delivery");
            Console.WriteLine("Express Shipment Created");

            var s3 = new Shipment("SH003", "International", 8, new DeliveryAddress("Cairo"), "Delivered");
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            // 1. Object Copying
            Console.WriteLine("Object Copying");
            Shipment assignedShipment = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(s1, assignedShipment)}");

            Shipment copiedShipment = s1.CopyShipment();
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object (CopyShipment): {ReferenceEquals(s1, copiedShipment)}");

            // 2. Shallow Copy
            Console.WriteLine("Shallow Copy");
            Shipment shallowCopy = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {s1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.DeliveryAddress.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.DeliveryAddress.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.DeliveryAddress.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.DeliveryAddress, shallowCopy.DeliveryAddress)}");

            // Reset address back to Cairo before Deep Copy test
            s1.DeliveryAddress.City = "Cairo";

            // 3. Deep Copy
            Console.WriteLine("Deep Copy");
            Shipment deepCopy = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {s1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.DeliveryAddress.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.DeliveryAddress.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.DeliveryAddress.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.DeliveryAddress, deepCopy.DeliveryAddress)}");

            // 4. Extension Methods
            Console.WriteLine("Extension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {s3.IsDelivered()}");

            // 5. Tracking Status & Partial Method
            Console.WriteLine("Tracking Status");
            s1.UpdateTrackingStatus("Out For Delivery");

            // 6. Static Utilities
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            // 7. Partial Method demonstration
            Console.WriteLine("Partial Method");
            s2.UpdateTrackingStatus("Delivered");

            Console.WriteLine("Assignment Completed");
        }
    }
}