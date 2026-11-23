using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class CoworkerNotFoundException : Exception
    {
        /*Exception to show no coworker is found with the given coworker ID.
        Used in GetCoworker() in the coworker repository.*/
        public CoworkerNotFoundException(int coworkerId) : base($"No coworker exists with the coworker ID: {coworkerId}.")
        {
        }
    }
}
