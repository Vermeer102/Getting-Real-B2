using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UC1;

namespace UseCaseOneGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CustomerController customerController;
        public MainWindow()
        {
            InitializeComponent();
            CustomerRepository customerRepository = new CustomerRepository();
            CoworkerRepository coworkerRepository = new CoworkerRepository();
            coworkerRepository.AddCoworkerToList(new Coworker("Peter", 100));
            coworkerRepository.AddCoworkerToList(new Coworker("Anette", 200));
            customerController = new CustomerController(customerRepository, coworkerRepository);
            customerController.RegisterCustomer("Anette", "Per Petersen", "+4512345678", "Perpetersen@email.dk", "Seebladsgade 1", 5000, "Odense C", 1);
            UpdateCustomerList();
        }

        private void btnRegisterCustomer_Click(object sender, RoutedEventArgs e)
        {
            RegisterCustomerDialog registerCustomerDialog = new RegisterCustomerDialog(customerController);
            if (registerCustomerDialog.ShowDialog() == true)
            {
                UpdateCustomerList();
            }
        }
        private void UpdateCustomerList()
        {
            string text = "";
            foreach (Customer c in customerController.GetAllCustomers())
            {
                text += $"{c.Name} {c.PhoneNumber} {c.Email} {c.Address} {c.PostalCode} {c.City} {c.CreatedBy.Name} {c.CustomerId}\n";
            }
            tbCustomersList.Text = text;
        }
    }
}