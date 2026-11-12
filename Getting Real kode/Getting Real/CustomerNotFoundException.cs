using System;
using System.Collections.Generic;
using System.Text;

namespace UC1
{
    public class CustomerNotFoundException : Exception
    {
        //Exception to show no customer is found with the given customer ID.
        //Used in RemoveFromList(), GetCustomer() and UpdateCustomer() in the customer repository.
        public CustomerNotFoundException(string phoneNumber) : base($"No customer exists with the phone number {phoneNumber}.")
        {
        }
    }
}
