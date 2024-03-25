using Essentium3D.DeD.TestHMI.ViewModels;
using Google.Protobuf.WellKnownTypes;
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

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        MainViewModel vm;
        public SettingsPage()
        {
            InitializeComponent();
            vm = ViewModelStorage.MainViewModel;
            this.DataContext = ViewModelStorage.MainViewModel;
        }

        private void Maintenance_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (vm.MaintenanceOptionIdx == 1)                       // Independent Z movement tab selected
            {
                bool ZMovementVisible = (bool)e.NewValue;
                if (ZMovementVisible)                               // Entering Independent Z movement tab
                {
                    vm.SavedXYSelected = vm.XYSelected;
                    vm.XYSelected = false;
                }
                else                                                // Leaving Independent Z movement tab
                    vm.XYSelected = vm.SavedXYSelected;
            }
        }
    }
}
