using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;
using Use_Case_2.Repositories;

namespace Use_Case_2.Controllers
{
    public class CustomerController
    {
        private CustomerRepository customerRepository;
        private CoworkerRepository coworkerRepository;

        public CustomerController(CustomerRepository customerRepository, CoworkerRepository coworkerRepository)
        {
            this.customerRepository = customerRepository;
            this.coworkerRepository = coworkerRepository;
        }

        public Customer RegisterCustomer(string createdByName, string name, string phoneNumber, string email, string address, int? postalCode, string city)
        {
            Customer existingCustomer = customerRepository.GetCustomerByPhoneNumber(phoneNumber);

            if (existingCustomer != null)
            {
                return existingCustomer;
            }

            Coworker createdBy = null;

            foreach (Coworker coworker in coworkerRepository.GetAllCoworkers())
            {
                if (coworker.Name == createdByName)
                {
                    createdBy = coworker;
                    break;
                }
            }

            if (createdBy == null)
            {
                throw new Exception("Medarbejderen blev ikke fundet.");
            }

            Customer customer = new Customer(createdBy, name, phoneNumber, email, address, postalCode, city);

            customerRepository.AddCustomer(customer);

            return customer;
        }

        public List<Customer> GetAllCustomers()
        {
            return customerRepository.GetAllCustomers();
        }
    }
}
