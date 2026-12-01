using GettingReal.Exceptions;
using GettingReal.Models;
using GettingReal.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for RegisterRepairTaskDialog.xaml
    /// </summary>
    public partial class RegisterRepairTaskDialog : Window
    {
        private RepairTaskController repairTaskController;
        private CustomerController customerController;
        private BikeController bikeController;
        public RegisterRepairTaskDialog(RepairTaskController repairTaskController, CustomerController customerController, BikeController bikeController)
        {
            InitializeComponent();
            this.repairTaskController = repairTaskController;
            this.customerController = customerController;
            this.bikeController = bikeController;
            DataContext = customerController;
        }
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (IsBikeOwnerValid() && CanSaveWithoutBike())
            {
                Coworker createdBy = (Coworker)cbCreatedBy.SelectedItem;
                Customer customer = SaveCustomer(createdBy);
                Bike? bike = SaveBike(customer);
                SaveRepairTask(bike, createdBy);
                DialogResult = true;
            }
        }
        //Stops the save if the frame number belongs to another customer
        private bool IsBikeOwnerValid()
        {
            bool isValid = true;
            if (!string.IsNullOrWhiteSpace(tbFrameNumber.Text))
            {
                try
                {
                    Bike bike = bikeController.GetBikeFromFrameNumber(tbFrameNumber.Text);
                    if (bike.OwnedBy.PhoneNumber != $"+45 {tbPhoneNumber.Text}")
                    {
                        MessageBox.Show($"Stelnummeret tilhører {bike.OwnedBy.Name}. Tjek stelnummer og telefonnummer.", "Forkert ejer");
                        isValid = false;
                    }
                }
                catch (BikeNotFoundException)
                {
                    //The bike is new
                }
            }
            return isValid;
        }
        //Asks the user, if bike or task is filled in without a frame number
        private bool CanSaveWithoutBike()
        {
            bool save = true;
            if ((!string.IsNullOrWhiteSpace(tbModel.Text) || !string.IsNullOrWhiteSpace(tbBrand.Text) || !string.IsNullOrWhiteSpace(tbColor.Text) || !string.IsNullOrWhiteSpace(tbDescription.Text)) && string.IsNullOrWhiteSpace(tbFrameNumber.Text))
            {
                MessageBoxResult result = MessageBox.Show("Stelnummer er ikke udfyldt. Cyklen og opgaven bliver ikke oprettet. Vil du stadig gemme?", "Stelnummer mangler", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.No)
                {
                    save = false;
                }
            }
            return save;
        }
        //Finds the customer from the phone number, or registers a new one
        private Customer SaveCustomer(Coworker createdBy)
        {
            int? postalCode = null;
            bool postalCodeParse = int.TryParse(tbPostalCode.Text, out int postalCodeResult);
            if (!string.IsNullOrWhiteSpace(tbPostalCode.Text))
            {
                //If the postal code is not a number, it is cleared
                if (postalCodeParse == false)
                {
                    tbPostalCode.Text = null;
                }
                else
                {
                    postalCode = postalCodeResult;
                }
            }
            //+45 is a label in the GUI, so it is added here
            string phoneNumber = $"+45 {tbPhoneNumber.Text}";
            Customer customer;
            try
            {
                customer = customerController.GetCustomerByPhoneNumber(phoneNumber);
            }
            catch (CustomerNotFoundException)
            {
                customerController.RegisterCustomer(createdBy, tbName.Text, phoneNumber, tbEmail.Text, tbAddress.Text, postalCode, tbCity.Text);
                customer = customerController.GetCustomerByPhoneNumber(phoneNumber);
            }
            return customer;
        }
        //Finds the bike from the frame number, or registers a new one. Null if no frame number
        private Bike? SaveBike(Customer customer)
        {
            Bike? bike = null;
            if (!string.IsNullOrWhiteSpace(tbFrameNumber.Text))
            {
                try
                {
                    bike = bikeController.GetBikeFromFrameNumber(tbFrameNumber.Text);
                }
                catch (BikeNotFoundException)
                {
                    bikeController.RegisterBike(customer, tbBrand.Text, tbModel.Text, tbFrameNumber.Text, tbColor.Text);
                    bike = bikeController.GetBikeFromFrameNumber(tbFrameNumber.Text);
                }
            }
            return bike;
        }
        //Only made if there is a description and a bike
        private void SaveRepairTask(Bike? bike, Coworker createdBy)
        {
            if (!string.IsNullOrWhiteSpace(tbDescription.Text) && bike != null)
            {
                repairTaskController.RegisterRepairTask(bike, tbDescription.Text, createdBy);
            }
        }
        //Closes the dialog without saving
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
        //Gem is only enabled when name, phone number and coworker are filled in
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
        //8 characters and only digits
        private bool IsPhoneNumberValid(string phoneNumber)
        {
            bool isPhoneNumberValid = false;
            if (phoneNumber.Length == 8)
            {
                isPhoneNumberValid = true;
            }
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
