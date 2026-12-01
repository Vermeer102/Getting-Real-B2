using GettingReal.Enums;
using GettingReal.Models;
using GettingReal.ViewModels;
using System.Windows;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for RepairTaskDialog.xaml
    /// </summary>
    public partial class RepairTaskDialog : Window
    {
        private RepairTask repairTask;
        private RepairTaskController repairTaskController;
        public RepairTaskDialog(RepairTask repairTask, RepairTaskController repairTaskController)
        {
            InitializeComponent();
            this.repairTask = repairTask;
            this.repairTaskController = repairTaskController;
            lblCaseNumber.Content = repairTask.CaseNumber;
            tbDescription.Text = repairTask.Description;
            //Selects the current status in the combobox
            switch (repairTask.Status)
            {
                case RepairStatus.NotStarted:
                    {
                        cbStatus.SelectedIndex = 0;
                        break;
                    }
                case RepairStatus.InProgress:
                    {
                        cbStatus.SelectedIndex = 1;
                        break;
                    }
                case RepairStatus.Done:
                    {
                        cbStatus.SelectedIndex = 2;
                        break;
                    }
            }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            RepairStatus status = RepairStatus.NotStarted;
            switch (cbStatus.SelectedIndex)
            {
                case 0:
                    {
                        status = RepairStatus.NotStarted;
                        break;
                    }
                case 1:
                    {
                        status = RepairStatus.InProgress;
                        break;
                    }
                case 2:
                    {
                        status = RepairStatus.Done;
                        break;
                    }
            }
            repairTaskController.UpdateStatus(repairTask, status);
            DialogResult = true;
        }
        //Closes the dialog without saving
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
