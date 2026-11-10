using System;
using System.Collections.Generic;
using System.Text;

namespace UC1
{
    public interface ICustomerRepository
    {
        int Count { get; }
        void AddCustomerToList(Customer customer);
        void RemoveCustomerFromList(int customerId);
        Customer GetCustomer(int customerId);
        List<Customer> GetAllCustomers();
        void UpdateCustomer(Customer customer);
    }
}
