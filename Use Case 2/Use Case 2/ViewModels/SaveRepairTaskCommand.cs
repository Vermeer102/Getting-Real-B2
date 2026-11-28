using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Use_Case_2.ViewModels
{
    public class SaveRepairTaskCommand : ICommand
    {
        private RegisterRepairTaskViewModel viewModel;

        public SaveRepairTaskCommand(RegisterRepairTaskViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            viewModel.SaveRepairTask();

            if (parameter is Window window)
            {
                window.DialogResult = true;
            }
        }
    }
}
