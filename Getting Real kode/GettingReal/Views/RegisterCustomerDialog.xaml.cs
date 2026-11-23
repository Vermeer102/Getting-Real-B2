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
using GettingReal.Exceptions;
using GettingReal.ViewModels;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for RegisterCustomerDialog.xaml
    /// </summary>
    public partial class RegisterCustomerDialog : Window
    {
        //The dialog gets the controller from MainWindow, so it only talks to the controller and never to the repositories
        CustomerController controller;
        public RegisterCustomerDialog(CustomerController customerController)
        {
            InitializeComponent();
            controller = customerController;
            DataContext = controller;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            //Postal code is optional, so it starts as null and only gets a value if the textbox has a number in it
            int? postalCode = null;
            bool postalCodeParse = int.TryParse(tbPostalCode.Text, out int postalCodeResult);
            if (!string.IsNullOrWhiteSpace(tbPostalCode.Text))
            {
                //If the text is not a number, the textbox is cleared and the customer is saved without a postal code
                if (postalCodeParse == false)
                {
                    tbPostalCode.Text = null;
                }
                else
                {
                    postalCode = postalCodeResult;
                }
            }
            //+45 is shown as a label next to the textbox, so it is added here when the phone number is sent on
            //The catches show the message from the exception, and the dialog stays open if something goes wrong
            try
            {
                controller.RegisterCustomer(cbCreatedBy.Text, tbName.Text, $"+45 {tbPhoneNumber.Text}", tbEmail.Text, tbAddress.Text, postalCode, tbCity.Text);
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
        //The save button is only enabled when name, a valid phone number and a coworker are filled in. The rest is optional
        //It is called every time one of those three fields changes
        private void UpdateSaveButton()
        {
           if (!string.IsNullOrWhiteSpace(tbName.Text) && cbCreatedBy.SelectedItem != null && IsPhoneNumberValid(tbPhoneNumber.Text))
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
        //Returns true if the phone number is exactly 8 characters and all of them are digits
        private bool IsPhoneNumberValid(string phoneNumber)
        {
            bool isPhoneNumberValid = false;
            phoneNumber = tbPhoneNumber.Text;
            if (phoneNumber.Length == 8)
            {
                isPhoneNumberValid = true;
            }
            //Goes through every character, and if one of them is not a digit the number is not valid
            for (int i = 0; i < phoneNumber.Length; i++)
            {
                if (!char.IsDigit(phoneNumber[i]))
                {
                    isPhoneNumberValid = false;
                    break;
                }
            }
            return isPhoneNumberValid;
        }
    }
}
