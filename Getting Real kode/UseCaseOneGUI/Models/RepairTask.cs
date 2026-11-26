using System;
using System.Collections.Generic;
using System.Text;
using UC1;

namespace UseCaseOneGUI.Models
{
    public class RepairTask
    {
        public int CaseNumber { get; private set; }
        public DateTime DropOffDate { get; set; }
        public string Description { get; set; } = "";
        public Bike Bike { get; set; }
        public Customer Customer { get; private set; }

        private static int nextTaskNumber = 1001;

        public RepairTask(Bike bike, Customer customer)
        {
            ArgumentNullException.ThrowIfNull(bike);
            ArgumentNullException.ThrowIfNull(customer);
            CaseNumber = nextTaskNumber;
            nextTaskNumber++;

            Bike = bike;
            Customer = customer;
        }

    }
}
