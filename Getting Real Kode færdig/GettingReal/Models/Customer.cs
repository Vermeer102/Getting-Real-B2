namespace GettingReal.Models
{
    public class Customer
    {
        public Coworker CreatedBy { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        //int? because the postal code is optional
        public int? PostalCode { get; set; }
        public string City { get; set; }
        public int CustomerId { get; }
        public DateTime DateOfCreation { get; }
        //Used when a new customer is registered
        public Customer(Coworker createdBy, string name, string phoneNumber, string email, string address, int? postalCode, string city, int customerId)
        {
            CreatedBy = createdBy;
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            PostalCode = postalCode;
            City = city;
            DateOfCreation = DateTime.Now.Date;
            CustomerId = customerId;
        }
        //Used when loading from the file, so the date is kept
        public Customer(Coworker createdBy, string name, string phoneNumber, string email, string address, int? postalCode, string city, int customerId, DateTime dateOfCreation)
        {
            CreatedBy = createdBy;
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            PostalCode = postalCode;
            City = city;
            DateOfCreation = dateOfCreation;
            CustomerId = customerId;
        }
    }
}
