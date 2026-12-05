using System;
using System.Collections.Generic;
using System.Text;

namespace AssOOP1
{
    internal struct DeliveryAddress
    {
        public string Street;
        public string City;
        public string State;
        public int BuildingNumber;
        public DeliveryAddress(string street, string city, string state, int buildingNumber)
        {
            Street = street;
            City = city;
            State = state;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{Street}, {BuildingNumber}, {City}, {State}";
        }
    }

}

