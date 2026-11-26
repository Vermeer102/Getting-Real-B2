using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using UC1;
using UseCaseOneGUI.Models;

namespace UseCaseOneGUI.ViewModels
{
    public class SaveRepairTaskCommand : ICommand
    {
        private RegisterRepairTaskViewModel viewModel;
        public event EventHandler? CanExecuteChanged;

        public SaveRepairTaskCommand(RegisterRepairTaskViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            int postalCode = int.Parse(viewModel.PostalCode);

            string phoneNumber = "+45 " + viewModel.PhoneNumber;

            viewModel.CustomerController.RegisterCustomer(
                viewModel.CreatedBy,
                viewModel.CustomerName,
                phoneNumber,
                viewModel.Email,
                viewModel.Address,
                postalCode,
                viewModel.City);

            Customer customer = viewModel.CustomerController
                .GetCustomerByPhoneNumber(phoneNumber);

            Bike bike = new Bike();

            bike.Brand = viewModel.Brand;
            bike.Model = viewModel.Model;
            bike.Color = viewModel.Color;
            bike.FrameNumber = viewModel.FrameNumber;

            viewModel.RepairTaskController.RegisterRepairTask(bike, customer, viewModel.DropOffDate, viewModel.Description);
        }
    }
}
