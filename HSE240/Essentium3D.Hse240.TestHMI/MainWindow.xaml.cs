using Essentium3D.Hse240.TestHMI.Views;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Essentium3D.Agito.Domain.Utilities;
using MahApps.Metro.Controls;

namespace Essentium3D.Hse240.TestHMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            try
            {

                var vm = new MainViewModel();
                DataContext = vm;
                //this.SimpleTestFrame.Content = new InitializingPage(vm);
                //this.AutoTestFrame.Content = new MachineSetupPage(vm);
                //this.AutoTestFrame.Content = new RecoveryPage(vm);
                //this.AutoTestFrame.Content = new MaintenancePage(vm);
            }
            catch (InvalidOperationException ex)
            {
                string msg = $"Connection Error {ex.Message}";
                Logger.WriteError(msg);
                MessageBox.Show(msg, "Check Connection!", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            catch (Exception ex)
            {
                throw;
                Close();
            }
        }
    }
}
