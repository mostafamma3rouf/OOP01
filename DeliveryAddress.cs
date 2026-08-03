using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    internal struct DeliveryAddress
    {
        // Create a DeliveryAddress
        private string _city { get; set; }
        private string _street { get; set; }
        private int _buildnumber { get; set; }
        public string City
        {
            get { return _city; }
            set { _city = value; }
        }
        public string Street
                    {
            get { return _street; }
            set { _street = value; }
        }
        public int BuildNumber
        {
            get { return _buildnumber; }
            set { _buildnumber = value; }
        }

        // A constructor that initializes all fields
        public DeliveryAddress(string City, string Street, int BuildNumber)
        {
            _city = City;
            _street = Street;
            _buildnumber = BuildNumber;
        }

        // A method that returns the complete address as one string
        public string GetFullAddress(DeliveryAddress address)
        {
            return $"Address: {address._city}, {address._street}, {address._buildnumber}";
        }

    }
}
