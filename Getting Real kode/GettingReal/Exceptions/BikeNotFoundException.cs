using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class BikeNotFoundException : Exception
    {
        public BikeNotFoundException(string frameNumber) : base($"Bike not found with the given frame number: {frameNumber}.")
        {
        }
    }
}
