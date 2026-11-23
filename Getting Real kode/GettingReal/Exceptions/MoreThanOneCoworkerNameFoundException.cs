using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class MoreThanOneCoworkerNameFoundException : Exception
    {
        //Exception to throw more than one coworker with the given name.
        public MoreThanOneCoworkerNameFoundException(string name) : base($"More than one coworker has the name {name}.")
        {
        }
    }
}
