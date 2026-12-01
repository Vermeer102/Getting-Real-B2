using GettingReal.Models;

namespace GettingReal.ViewModels
{
    public class CustomerController
    {
        private readonly ICustomerRepository customerRepo;
        public List<Coworker> Coworkers { get; set; }
        public CustomerController(ICustomerRepository customerRepo, ICoworkerRepository coworkerRepo)
        {
            this.customerRepo = customerRepo;
            Coworkers = coworkerRepo.GetAllCoworkers();
        }
        //Registers a new customer in the CustomerRepo.
        public void RegisterCustomer(Coworker createdBy, string name, string phoneNumber, string email, string address, int? postalCode, string city)
        {
            int customerId = customerRepo.GetNextCustomerId();
            Customer customer = new Customer(createdBy, name, phoneNumber, email, address, postalCode, city, customerId);
            customerRepo.AddCustomerToList(customer);
        }
        //Returns a list of all customers.
        public List<Customer> GetAllCustomers()
        {
            return customerRepo.GetAllCustomers();
        }
        //Returns the customer with the given phone number.
        public Customer GetCustomerByPhoneNumber(string phoneNumber)
        {
            return customerRepo.GetCustomerByPhoneNumber(phoneNumber);
        }
    }
}
