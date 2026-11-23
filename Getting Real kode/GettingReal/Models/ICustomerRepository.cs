using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
{
    public interface ICustomerRepository
    {
        int Count { get; }
        void AddCustomerToList(Customer customer);
        void RemoveCustomerFromList(string phoneNumber);
        Customer GetCustomerByPhoneNumber(string phoneNumber);
        List<Customer> GetAllCustomers();
        void UpdateCustomer(Customer customer);
    }
}
