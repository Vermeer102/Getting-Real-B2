using System;
using System.Collections.Generic;
using System.Text;

namespace Use_Case_2.Models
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
        public DateTime DateOfCreation { get; }

        public Customer(Coworker createdBy, string name, string phoneNumber,
            string email, string address, int? postalCode, string city)
        {
            CreatedBy = createdBy;
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            PostalCode = postalCode;
            City = city;
            DateOfCreation = DateTime.Now;
        }
    }
}
