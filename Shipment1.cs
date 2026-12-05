
using System;

namespace AssOOP1
{
    internal class Shipment
    {
        private readonly string TrackingCode;
        private string Description = "Unknown";
        private double Weight = 1.0;
        private decimal DeliviryFee = 50m;
        private DeliveryAddress Destination;

        // Constructor 1
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            }

            TrackingCode = trackingCode;
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliviryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid tracking code.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid description.");

            if (!double.IsFinite(weight) || weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight));

            if (deliviryFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(deliviryFee));

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliviryFee = deliviryFee;
            Destination = destination;
        }

        // TrackingCode: getter only
        public string getTrackingCode()
        {
            return TrackingCode;
        }

        // Description property
        public string description
        {
            get { return Description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    Description = value;
            }
        }

        // Weight property
        public double weight
        {
            get { return Weight; }
            set
            {
                if (double.IsFinite(value) && value > 0)
                    Weight = value;
            }
        }

        // DeliveryFee property
        public decimal deliveryFee
        {
            get { return DeliviryFee; }
            private set
            {
                if (value > 0)
                    DeliviryFee = value;
            }
        }

        // Destination property
        public DeliveryAddress destination
        {
            get { return Destination; }
            set { Destination = value; }
        }

        // Calculated property
        public decimal EstimatedCost
        {
            get { return deliveryFee + ((decimal)weight * 5); }
        }

        // Update delivery fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryFee = newFee;
        }

        // Print shipment
        public void PrintShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliviryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination Address: {Destination.GetFullAddress()}");
        }
    }
}
