using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class CoworkerAlreadyExistsException : Exception
    {
        //Exception to be used if coworker ID is already assigned to another coworker, when creating a new coworker.
        public CoworkerAlreadyExistsException(int coworkerId) : base($"A coworker is already assigned the coworker ID {coworkerId}.")
        {
        }
    }
}
