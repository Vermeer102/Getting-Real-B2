using GettingReal.Exceptions;
using System.IO;

namespace GettingReal.Models
{
    public class CustomerRepository : ICustomerRepository
    {
        /*
          The CustomerRepository is created with CRUD in mind.
          Therefore the only responsibilities in the repository concerns the functions described in the CRUD principles
         */
        private List<Customer> customers = new List<Customer>();
        //Used in MainWindow to check for test data
        public int Count
        {
            get { return customers.Count; }
        }
        //Adds a customer to the list. Does not add if the phone number is already in use.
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
                SaveToFile();
            }
            else
            {
                throw new CustomerAlreadyExistsException(customer.PhoneNumber);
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
        //Returns a copy of the existing list to protect against making changes without the AddCustomerToList method.
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customerListCopy = new List<Customer>(customers);
            return customerListCopy;
        }
        //Find the next customer id, by looking at the highest given number.
        public int GetNextCustomerId()
        {
            int highestCustomerId = 0;
            foreach (Customer c in customers)
            {
                if (c.CustomerId > highestCustomerId)
                {
                    highestCustomerId = c.CustomerId;
                }
            }
            return highestCustomerId + 1;
        }
        //Saves all customers in the file
        public void SaveToFile()
        {
            using (StreamWriter writer = new StreamWriter("customers.txt"))
            {
                foreach (Customer c in customers)
                {
                    writer.WriteLine($"{c.CreatedBy.CoworkerId};{c.Name};{c.PhoneNumber};{c.Email};{c.Address};{c.PostalCode};{c.City};{c.CustomerId};{c.DateOfCreation}");
                }
            }
        }
        //[0] CoworkerId [1] Name [2] PhoneNumber [3] Email [4] Address [5] PostalCode [6] City [7] CustomerId [8] DateOfCreation
        public void LoadFromFile(ICoworkerRepository coworkerRepo)
        {
            if (File.Exists("customers.txt"))
            {
                using (StreamReader reader = new StreamReader("customers.txt"))
                {
                    string? line = reader.ReadLine();
                    while (line != null)
                    {
                        string[] parts = line.Split(';');
                        Coworker createdBy = coworkerRepo.GetCoworker(int.Parse(parts[0]));
                        int? postalCode = null;
                        if (!string.IsNullOrWhiteSpace(parts[5]))
                        {
                            postalCode = int.Parse(parts[5]);
                        }
                        Customer customer = new Customer(createdBy, parts[1], parts[2], parts[3], parts[4], postalCode, parts[6], int.Parse(parts[7]), DateTime.Parse(parts[8]));
                        //Not AddCustomerToList, because it would save the file while reading it
                        customers.Add(customer);
                        line = reader.ReadLine();
                    }
                }
            }
        }
    }
}
