using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    internal struct Shipment
    {
        // private fields
        private string _trackingcode { get; set; }
        private string _description { get; set; }
        private double _weight { get; set; }
        private double _deliveryfee { get; set; }

        // public property:
        public DeliveryAddress Destination { get; set; }

        // encapsulation using public properties 
        public string TrackingCode
        {
            get { return _trackingcode; }
            private set 
            {
                if (string.IsNullOrEmpty(value))
                {
                    _trackingcode = value;
                }
            }
        }
        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _description = value;
                }
            }
        }
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }
        public double Deliveryfee
        {
            get { return _deliveryfee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryfee = value;
                }
            }
        }

        public double EstimatedCost
        {
            get
            {
                return _deliveryfee + _weight * 5;
            }
        }

        // Add constructor overloading to Shipment
        public Shipment(string trackingCode)
        {
            _trackingcode = "";
            _description = "";
            _weight = 0;
            _deliveryfee = 0;
            Deliveryfee = 0;
        }
        public Shipment(string trackingCode, string description, double weight, double deliveryfee, DeliveryAddress destination)
        {
            _trackingcode = trackingCode;
            _description = description;
            _weight = weight;
            _deliveryfee = deliveryfee;
            Destination = new DeliveryAddress();
        }
        // Add methods to Shipment:
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                _deliveryfee = (double)newFee;
            }
            return (decimal)_deliveryfee;
        }
        // Print
        public void PrintShipment() => Console.WriteLine($"Tracking Code: {_trackingcode},\nDescription: {_description},\nWeight: {_weight},\nDelivery Fee: {_deliveryfee},\nDestination: {Destination.GetFullAddress(Destination)}");

    }
}
