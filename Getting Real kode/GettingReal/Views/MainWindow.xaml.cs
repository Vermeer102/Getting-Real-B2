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
<<<<<<<< HEAD:Getting Real kode/GettingReal/Views/MainWindow.xaml.cs
using GettingReal.Models;
using GettingReal.ViewModels;
========
using UC1;
using UseCaseOneGUI.Models;
using UseCaseOneGUI.ViewModels;
using UseCaseOneGUI.Views;
>>>>>>>> UC2:Getting Real kode/UseCaseOneGUI/Views/MainWindow.xaml.cs

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //The controller is a field because it is used in the other methods too, the repositories are only needed in the constructor
        CustomerController customerController;
        private RepairTaskController repairTaskController; 
        public MainWindow()
        {
            InitializeComponent();
            RepairTaskRepository repairTaskRepository = new RepairTaskRepository();
            repairTaskController = new RepairTaskController(repairTaskRepository);
    

            UpdateRepairTaskList();

            CustomerRepository customerRepository = new CustomerRepository();
            CoworkerRepository coworkerRepository = new CoworkerRepository();

            //Two coworkers and one customer are added from the start as test data
            coworkerRepository.AddCoworkerToList(new Coworker("Peter", 100));
            coworkerRepository.AddCoworkerToList(new Coworker("Anette", 200));

            customerController = new CustomerController(customerRepository, coworkerRepository);

            customerController.RegisterCustomer("Anette", "Per Petersen", "+45 12345678", "Perpetersen@email.dk", "Seebladsgade 1", 5000, "Odense C");

            DataContext = customerController;
        }

        private void btnRegisterCustomer_Click(object sender, RoutedEventArgs e)
        {
            RegisterRepairTaskDialog dialog = new RegisterRepairTaskDialog(
                customerController,
                repairTaskController);

            dialog.ShowDialog();
        }
        //Shows the customers in the datagrid


        private void UpdateRepairTaskList()
        {
            dgShowListOfRepairTasks.ItemsSource =
            repairTaskController.GetAllRepairTasks();
        }

    }
}