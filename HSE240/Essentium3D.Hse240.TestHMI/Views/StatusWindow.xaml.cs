using Essentium3D.Hse240.TestHMI.ViewModels;
using System.Windows;

namespace Essentium3D.Hse240.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for StatusWindow.xaml
    /// </summary>
    public partial class StatusWindow : Window
    {
        public StatusWindow(MainViewModel ViewModel)
        {
            DataContext = ViewModel;
            InitializeComponent();
        }
    }
}
