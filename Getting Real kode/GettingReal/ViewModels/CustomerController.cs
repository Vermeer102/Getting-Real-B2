using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using GettingReal.Exceptions;
using GettingReal.Models;

namespace GettingReal.ViewModels
{
    public class CustomerController
    {
        private readonly ICustomerRepository customerRepo;

        public ICoworkerRepository CoworkerRepo { get; set; }
        //The coworkers are used in the combobox in the dialog
        public List<Coworker> Coworkers { get; set; }
        //The controller gets the repositories as interfaces, so it does not depend on the specific classes
        public CustomerController(ICustomerRepository customerRepo, ICoworkerRepository coworkerRepo)
        {
            this.customerRepo = customerRepo;
            this.CoworkerRepo = coworkerRepo;
            Coworkers = coworkerRepo.GetAllCoworkers();
        }
        //Registers a new customer with the responsible coworker found by name. Throws CoworkerNameNotFoundException if no coworker has the name, and MoreThanOneCoworkerNameFoundException if several do.
        public void RegisterCustomer(string createdByName, string name, string phoneNumber, string email, string address, int? postalCode, string city)
        {
            List<Coworker> foundCoworkersByName = CoworkerRepo.FindCoworkersByName(createdByName);
            if (foundCoworkersByName.Count == 0)
            {
                throw new CoworkerNameNotFoundException(createdByName);
            }
            else if (foundCoworkersByName.Count > 1)
            {
                throw new MoreThanOneCoworkerNameFoundException(createdByName);
            }
            else
            {
                //saves the coworker as the argument createdBy. Creates new instance of the customer object. Saves the object to the list.
                Coworker createdBy = foundCoworkersByName[0];
                Customer customer = new Customer(createdBy, name, phoneNumber, email, address, postalCode, city);
                customerRepo.AddCustomerToList(customer);
            }
        }
        public List<Customer> GetAllCustomers()
        {
            return customerRepo.GetAllCustomers();
        }
        public Customer GetCustomerByPhoneNumber(string phoneNumber)
        {
            return customerRepo.GetCustomerByPhoneNumber(phoneNumber);
        }
    }
}
