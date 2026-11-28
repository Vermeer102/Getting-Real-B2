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
using Use_Case_2.ViewModels;

namespace Use_Case_2.Views
{
    /// <summary>
    /// Interaction logic for RegisterRepairTaskWindow.xaml
    /// </summary>
    public partial class RegisterRepairTaskWindow : Window
    {
        public RegisterRepairTaskWindow(RegisterRepairTaskViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
