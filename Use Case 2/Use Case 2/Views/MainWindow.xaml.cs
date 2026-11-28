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
using Use_Case_2.Controllers;
using Use_Case_2.Repositories;
using Use_Case_2.ViewModels;
using Use_Case_2.Views;

namespace Use_Case_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private CustomerController customerController;
        private CoworkerController coworkerController;
        private RepairTaskController repairTaskController;

        public MainWindow()
        {
            InitializeComponent();

            // Opret repositories
            CustomerRepository customerRepository = new CustomerRepository();
            CoworkerRepository coworkerRepository = new CoworkerRepository();
            RepairTaskRepository repairTaskRepository = new RepairTaskRepository();

            // Opret controllers
            coworkerController = new CoworkerController(coworkerRepository);

            customerController = new CustomerController(
                customerRepository,
                coworkerRepository);

            repairTaskController = new RepairTaskController(
                repairTaskRepository);

            // Registrer medarbejdere
            coworkerController.RegisterCoworker("Peter");
            coworkerController.RegisterCoworker("Annette");

            // Vis eksisterende reparationsopgaver
            UpdateRepairTaskList();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterRepairTaskViewModel viewModel =
                new RegisterRepairTaskViewModel(
                    customerController,
                    coworkerController,
                    repairTaskController);

            RegisterRepairTaskWindow window =
                new RegisterRepairTaskWindow(viewModel);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                UpdateRepairTaskList();
            }
        }

        private void UpdateRepairTaskList()
        {
            RepairTasksDataGrid.ItemsSource =
                repairTaskController.GetAllRepairTasks();
        }
    }
}
