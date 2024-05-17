using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DeD.TestHMI.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Essentium3D.DeD.TestHMI.Views
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page, IDescribe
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

        private void SetLevelButton1_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.SetLevelButton1));
        }

        private void SetLevelButton2_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.SetLevelButton2));
        }

        private void SetLevelButton3_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.SetLevelButton3));
        }

        private void ApplyLevelOffsets_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.ApplyLevelOffsets));
        }

        private void SaveLevelOffsets_Click(object sender, RoutedEventArgs e)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.SaveLevelOffsets));
        }

        #region IDescribe

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <returns></returns>
        public string Describe() { return "MaintenancePage"; }

        #endregion
    }
}
