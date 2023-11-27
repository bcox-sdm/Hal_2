using Essentium3D.Hse240.TestHMI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Essentium3D.Hse240.TestHMI.Views
{
    
    /// <summary>
    /// Interaction logic for CanisterStatus.xaml
    /// </summary>
    public partial class CanisterStatus : Window
    {
        private readonly MainViewModel mainViewModel;

        public CanisterStatus(MainViewModel ViewModel)
        {
            mainViewModel = ViewModel;
            InitializeComponent();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            mainViewModel.ShowCanisterStatusWindow = false;
            e.Cancel = true;
        }
    }
}
