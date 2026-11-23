using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
{
    public class Customer
    {
        public Coworker CreatedBy { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int? PostalCode { get; set; }
        public string City { get; set; }
        public int CustomerId { get; }
        public DateTime DateOfCreation { get; }
        public Customer(Coworker createdBy, string name, string phoneNumber, string email, string address, int? postalCode, string city)
        {
            CreatedBy = createdBy;
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            PostalCode = postalCode;
            City = city; 
            DateOfCreation = DateTime.Now.Date;
        }

        //Copies all properties from another customer into this one. Placed in Customer, because the class knows its own properties (Information Expert), so UpdateCustomer in the repository does not need to.
        public void UpdateFrom(Customer other)
        {
            CreatedBy = other.CreatedBy;
            Name = other.Name;
            PhoneNumber = other.PhoneNumber;
            Email = other.Email;
            Address = other.Address;
            PostalCode = other.PostalCode;
            City = other.City;
        }
    }
}
