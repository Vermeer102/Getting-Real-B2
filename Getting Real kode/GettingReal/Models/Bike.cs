using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
{
    public class Bike
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string SerialNumber { get; set; }
        public Customer OwnedBy { get; }
        public Bike(string brand, string model, string color, string serialNumber, Customer ownedBy)
        {
            Brand = brand;
            Model = model;
            Color = color;
            SerialNumber = serialNumber;
            OwnedBy = ownedBy;
        }
    }
}
