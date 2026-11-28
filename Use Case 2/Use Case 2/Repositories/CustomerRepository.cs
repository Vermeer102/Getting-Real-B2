using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;

namespace Use_Case_2.Repositories
{
    public class CustomerRepository
    {
        private List<Customer> customers = new List<Customer>();

        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
        }

        public Customer? GetCustomerByPhoneNumber(string phoneNumber)
        {
            foreach (Customer customer in customers)
            {
                if (customer.PhoneNumber == phoneNumber)
                {
                    return customer;
                }
            }

            return null;
        }

        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(customers);
        }
    }
}
