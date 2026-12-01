using GettingReal.ViewModels;
using System.Windows;

namespace GettingReal.Views
{
    /// <summary>
    /// Interaction logic for BikeListWindow.xaml
    /// </summary>
    public partial class BikeListWindow : Window
    {
        private BikeController bikeController;
        public BikeListWindow(BikeController bikeController)
        {
            InitializeComponent();
            this.bikeController = bikeController;
            UpdateBikeList();
        }
        //Shows the bikes in the datagrid
        private void UpdateBikeList()
        {
            dgShowListOfBikes.ItemsSource = bikeController.GetAllBikesFromList();
        }
    }
}
