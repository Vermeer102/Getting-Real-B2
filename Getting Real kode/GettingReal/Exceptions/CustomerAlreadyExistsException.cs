using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class CustomerAlreadyExistsException : Exception
    {
        //Exception to be used if the phone number is already assigned to another customer, when creating a new customer.
        public CustomerAlreadyExistsException(string phoneNumber) : base($"A customer is already assigned with the phone number {phoneNumber}.")
        {
        }
    }
}
