using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class BikeAlreadyExistsException : Exception
    {
        //Exception to be thrown if the bike already exists with the given frame number
        public BikeAlreadyExistsException(string frameNumber) : base($"A bike already exists with the frame number: {frameNumber}")
        {
        }
    }
}
