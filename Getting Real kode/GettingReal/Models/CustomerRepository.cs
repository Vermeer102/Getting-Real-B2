using System;
using System.Collections.Generic;
using System.Text;
using GettingReal.Exceptions;

namespace GettingReal.Models
{
    public class CustomerRepository : ICustomerRepository
    {
        /* 
          The CustomerRepository is created with CRUD in mind.
          Therefore the only responsibilities in the repository concerns the functions described in the CRUD principles
         */
        private List<Customer> customers = new List<Customer>();
        public int Count
        {
            get { return customers.Count; }
        }
        //Add a customer to the list. Does not add if the phone number is already in use.
        public void AddCustomerToList(Customer customer)
        {
            bool exists = false;
            foreach (Customer c in customers)
            {
                if (customer.PhoneNumber == c.PhoneNumber)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                customers.Add(customer);
            }
            else
            {
                throw new CustomerAlreadyExistsException(customer.PhoneNumber);
            }
        }
        //Remove customer. This only works if the customer exists.
        public void RemoveCustomerFromList(string phoneNumber)
        {
            Customer? customer = null;
            foreach (Customer c in customers)
            {
                if (c.PhoneNumber == phoneNumber)
                {
                    customer = c;
                    break;
                }
            }
            if (customer != null)
            {
                customers.Remove(customer);
            }
            else
            {
                throw new CustomerNotFoundException(phoneNumber);
            }
        }
        //Retrieves the customer from the phone number. Only works if customer exists
        public Customer GetCustomerByPhoneNumber(string phoneNumber)
        {
            Customer? customer = null;
            foreach (Customer c in customers)
            {
                if (c.PhoneNumber == phoneNumber)
                {
                    customer = c;
                    break;
                }
            }
            if (customer == null)
            {
                throw new CustomerNotFoundException(phoneNumber);
            }
            return customer;
        }
        //Returns a copy of the existing list to protect against making changes without the Add and Remove methods.
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customerListCopy = new List<Customer>(customers);
            return customerListCopy;
        }
        //A method to update a given customer. Only works if customer exists. Uses UpdateFrom in the Customer class
        public void UpdateCustomer(Customer customer)
        {
            bool exists = false;
            foreach (Customer c in customers)
            {
                if (customer.PhoneNumber == c.PhoneNumber)
                {
                    exists = true;
                    c.UpdateFrom(customer);
                    break;
                }
            }
            if (!exists)
            {
                throw new CustomerNotFoundException(customer.PhoneNumber);
            }
        }
    }
}
