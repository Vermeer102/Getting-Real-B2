using System;
using System.Collections.Generic;
using System.Text;

namespace UC1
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
        //Add a customer to the list. Does not add if customer ID is already in use.
        public void AddCustomerToList(Customer customer)
        {
            bool exists = false;
            foreach (Customer c in customers)
            {
                if (customer.CustomerId == c.CustomerId)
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
                throw new CustomerAlreadyExistsException(customer.CustomerId);
            }
        }
        //Remove customer. This only works if the customer exists.
        public void RemoveCustomerFromList(int customerId)
        {
            Customer? customer = null;
            foreach (Customer c in customers)
            {
                if (c.CustomerId == customerId)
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
                throw new CustomerNotFoundException(customerId);
            }
        }
        //Retrieve a customer from the customer ID. Only works if customer exists.
        public Customer GetCustomer(int customerId)
        {
            Customer? customer = null;
            foreach (Customer c in customers)
            {
                if (c.CustomerId == customerId)
                {
                    customer = c;
                    break;
                }
            }
            if (customer == null)
            {
                throw new CustomerNotFoundException(customerId);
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
                if (customer.CustomerId == c.CustomerId)
                {
                    exists = true;
                    c.UpdateFrom(customer);
                    break;
                }
            }
            if (!exists)
            {
                throw new CustomerNotFoundException(customer.CustomerId);
            }
        }
    }
}
