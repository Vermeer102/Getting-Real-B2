using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Exceptions
{
    public class CustomerNotFoundException : Exception
    {
        //Exception to show no customer is found with the given phone number.
        //Used in RemoveCustomerFromList(), GetCustomerByPhoneNumber() and UpdateCustomer() in the customer repository.
        public CustomerNotFoundException(string phoneNumber) : base($"No customer exists with the phone number {phoneNumber}.")
        {
        }
    }
}
