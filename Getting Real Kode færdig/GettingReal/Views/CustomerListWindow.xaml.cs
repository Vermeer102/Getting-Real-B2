using GettingReal.ViewModels;
using System.Windows;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for CustomerListWindow.xaml
    /// </summary>
    public partial class CustomerListWindow : Window
    {
        private CustomerController customerController;
        public CustomerListWindow(CustomerController customerController)
        {
            InitializeComponent();
            this.customerController = customerController;
            UpdateCustomerList();
        }
        //Shows the customers in the datagrid
        private void UpdateCustomerList()
        {
            dgShowListOfCustomers.ItemsSource = customerController.GetAllCustomers();
        }
    }
}
