using Essentium3D.DeD.TestHMI.ViewModels;
using System.Windows;

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for StatusWindow.xaml
    /// </summary>
    public partial class StatusWindow : Window
    {
        private MainViewModel mainViewModel;

        public StatusWindow(MainViewModel ViewModel)
        {
            mainViewModel = ViewModel;
            DataContext = ViewModel;
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.Manual;
            this.Top = 0;
            this.Left = System.Windows.SystemParameters.PrimaryScreenWidth/2 + 100;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            mainViewModel.ShowStatusWindow = false;
            e.Cancel = true;
        }

        private void StatusView_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
