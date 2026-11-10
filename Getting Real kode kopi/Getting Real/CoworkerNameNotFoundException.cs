using System;
using System.Collections.Generic;
using System.Text;

namespace UC1
{
    public class CoworkerNameNotFoundException : Exception
    {
        //Thrown when no coworker is found with the given name.
        public CoworkerNameNotFoundException(string name) : base($"No coworker is named {name}.")
        {
        }
    }
}
