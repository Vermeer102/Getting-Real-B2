using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GettingReal.ViewModels;
using GettingReal.Models;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for RegisterRepairTaskDialog.xaml
    /// </summary>
    public partial class RegisterRepairTaskDialog : Window
    {

        public RegisterRepairTaskDialog(CustomerController customerController, RepairTaskController repairTaskController)
        {
            InitializeComponent();

            DataContext = new RegisterRepairTaskViewModel(customerController, repairTaskController);
        }
    }
}
