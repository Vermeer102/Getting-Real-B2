using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace UC1
{
    public class CustomerController : INotifyPropertyChanged
    {
        private readonly ICustomerRepository customerRepo;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICoworkerRepository coworkerRepo { get; set; }
        public List<Coworker> Coworkers { get; set; }
        public CustomerController(ICustomerRepository customerRepo, ICoworkerRepository coworkerRepo)
        {
            this.customerRepo = customerRepo;
            this.coworkerRepo = coworkerRepo;
            Coworkers = coworkerRepo.GetAllCoworkers();
        }
        //Registers a new customer with the responsible coworker found by name. Throws CoworkerNameNotFoundException if no coworker has the name, and MoreThanOneCoworkerNameFoundException if several do.
        public void RegisterCustomer(string createdByName, string name, string phoneNumber, string email, string address, int postalCode, string city, int customerId)
        {
            List<Coworker> foundCoworkersByName = coworkerRepo.FindCoworkersByName(createdByName);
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
                Customer customer = new Customer(createdBy, name, phoneNumber, email, address, postalCode, city, customerId);
                customerRepo.AddCustomerToList(customer);
            }
        }
        public List<Customer> GetAllCustomers()
        {
            return customerRepo.GetAllCustomers();
        }
    }
}
