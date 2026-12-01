using GettingReal.Models;
using GettingReal.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CustomerController customerController;
        private BikeController bikeController;
        private RepairTaskController repairTaskController;
        public MainWindow()
        {
            InitializeComponent();
            CustomerRepository customerRepository = new CustomerRepository();
            CoworkerRepository coworkerRepository = new CoworkerRepository();
            BikeRepository bikeRepository = new BikeRepository();
            RepairTaskRepository repairTaskRepository = new RepairTaskRepository();

            //The coworkers are not saved in a file
            Coworker peter = new Coworker("Peter", 101);
            Coworker annette = new Coworker("Annette", 102);
            coworkerRepository.AddCoworkerToList(peter);
            coworkerRepository.AddCoworkerToList(annette);

            //Bikes need the customers, and repair tasks need the bikes
            customerRepository.LoadFromFile(coworkerRepository);
            bikeRepository.LoadFromFile(customerRepository);
            repairTaskRepository.LoadFromFile(bikeRepository, coworkerRepository);

            customerController = new CustomerController(customerRepository, coworkerRepository);
            repairTaskController = new RepairTaskController(repairTaskRepository);
            bikeController = new BikeController(bikeRepository);

            //Test data is only added if there are no customers
            if (customerRepository.Count == 0)
            {
                customerController.RegisterCustomer(annette, "Per Petersen", "+45 12345678", "Perpetersen@email.dk", "Seebladsgade 1", 5000, "Odense C");
                bikeController.RegisterBike(customerController.GetCustomerByPhoneNumber("+45 12345678"), "Kildemoes", "City", "WBK123456", "Sort");
                repairTaskController.RegisterRepairTask(bikeController.GetBikeFromFrameNumber("WBK123456"), "Punkteret forhjul", annette);
            }
            UpdateRepairTaskList();
        }
        //Updates the repair tasks in the datagrid
        private void UpdateRepairTaskList()
        {
            dgShowListOfRepairTasks.ItemsSource = repairTaskController.GetAllRepairTasks();
        }
        //Opens the customer list
        private void btnOpenCustomerList_Click(object sender, RoutedEventArgs e)
        {
            CustomerListWindow customerListWindow = new CustomerListWindow(customerController);
            customerListWindow.ShowDialog();
        }
        //Opens the bike list
        private void btnOpenBikeList_Click(object sender, RoutedEventArgs e)
        {
            BikeListWindow bikeListWindow = new BikeListWindow(bikeController);
            bikeListWindow.ShowDialog();
        }
        //Opens the dialog. The list is only updated if something was saved
        private void btnOpenRegisterWindow_Click(object sender, RoutedEventArgs e)
        {
            RegisterRepairTaskDialog registerDialog = new RegisterRepairTaskDialog(repairTaskController, customerController, bikeController);
            if (registerDialog.ShowDialog() == true)
            {
                UpdateRepairTaskList();
            }
        }
        //Opens the selected repair task
        private void btnOpenRepairTask_Click(object sender, RoutedEventArgs e)
        {
            RepairTask selectedTask = (RepairTask)dgShowListOfRepairTasks.SelectedItem;
            RepairTaskDialog taskDialog = new RepairTaskDialog(selectedTask, repairTaskController);
            if (taskDialog.ShowDialog() == true)
            {
                UpdateRepairTaskList();
            }
        }
        //Se opgave is only enabled when a repair task is selected
        private void dgShowListOfRepairTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RepairTask selectedTask = (RepairTask)dgShowListOfRepairTasks.SelectedItem;
            if (selectedTask != null)
            {
                btnOpenRepairTask.IsEnabled = true;
            }
            else
            {
                btnOpenRepairTask.IsEnabled = false;
            }
        }
    }
}
