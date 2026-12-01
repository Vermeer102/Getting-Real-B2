using GettingReal.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace GettingReal.ViewModels
{
    public class RegisterRepairTaskViewModel
    {
        public SaveRepairTaskCommand SaveCommand { get; set; }
        //Customer detail//
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string CreatedBy { get; set; }
        //Bike detail//
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string FrameNumber { get; set; }
        //RepairTask detail//
        public DateTime DropOffDate { get; set; }
        public string Description { get; set; }

        private CustomerController customerController;
        private RepairTaskController repairTaskController;
        public CustomerController CustomerController
        {
            get { return customerController; }
        }

        public RepairTaskController RepairTaskController
        {
            get { return repairTaskController; }

        }
        //The coworkers are shown in the combobox, they come from the customer controller
        public List<Coworker> Coworkers
        {
            get { return customerController.Coworkers; }
        }

        public RegisterRepairTaskViewModel(CustomerController customerController, RepairTaskController repairTaskController)
        {
            this.customerController = customerController;
            this.repairTaskController = repairTaskController;

            SaveCommand = new SaveRepairTaskCommand(this);
        }


    }
}
