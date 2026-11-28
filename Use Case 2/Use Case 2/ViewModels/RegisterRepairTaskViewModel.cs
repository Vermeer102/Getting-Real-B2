using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Use_Case_2.Controllers;
using Use_Case_2.Models;


namespace Use_Case_2.ViewModels
{
    public class RegisterRepairTaskViewModel
    {
        public ICommand SaveCommand { get; set; }
        // Customer details
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int? PostalCode { get; set; }
        public string City { get; set; }
        public string CreatedBy { get; set; }

        // Bike details
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string FrameNumber { get; set; }

        // Repair task details
        public DateTime DropOffDate { get; set; }
        public string Description { get; set; }

        // Controllers
        private CustomerController customerController;
        private CoworkerController coworkerController;
        private RepairTaskController repairTaskController;

        public List<Coworker> Coworkers
        {
            get { return coworkerController.GetAllCoworkers(); }
        }

        public RegisterRepairTaskViewModel(
            CustomerController customerController,
            CoworkerController coworkerController,
            RepairTaskController repairTaskController)
        {
            this.customerController = customerController;
            this.coworkerController = coworkerController;
            this.repairTaskController = repairTaskController;

            SaveCommand = new SaveRepairTaskCommand(this);
        }


        public void SaveRepairTask()
        {
            Customer customer = customerController.RegisterCustomer(
                CreatedBy,
                CustomerName,
                PhoneNumber,
                Email,
                Address,
                PostalCode,
                City
            );

            Bike bike = new Bike
            {
                Brand = Brand,
                Model = Model,
                Color = Color,
                FrameNumber = FrameNumber
            };

            repairTaskController.RegisterRepairTask(
                bike,
                customer,
                DateTime.Today,
                Description
            );
        }

    }
}

