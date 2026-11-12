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
using UC1;

namespace UseCaseOneGUI
{
    /// <summary>
    /// Interaction logic for RegisterCustomerDialog.xaml
    /// </summary>
    public partial class RegisterCustomerDialog : Window
    {
        CustomerController controller;
        public RegisterCustomerDialog(CustomerController customerController)
        {
            InitializeComponent();
            controller = customerController;
            DataContext = controller;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            
            try
            {
                controller.RegisterCustomer(cbCreatedBy.Text, tbName.Text, $"+45 {tbPhoneNumber.Text}", tbEmail.Text, tbAddress.Text, int.Parse(tbPostalCode.Text), tbCity.Text);
                DialogResult = true;
            }
            catch (CoworkerNameNotFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (MoreThanOneCoworkerNameFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (CustomerAlreadyExistsException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
        private void UpdateSaveButton()
        {
           if (!string.IsNullOrWhiteSpace(tbName.Text) && !string.IsNullOrWhiteSpace(tbPhoneNumber.Text) && cbCreatedBy.SelectedItem != null)
            {
                btnOk.IsEnabled = true;
            }
           else
            {
                btnOk.IsEnabled = false;
            }
        }

        private void tbName_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateSaveButton();
        }

        private void tbPhoneNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateSaveButton();
        }

        private void cbCreatedBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSaveButton();
        }
    }
}
