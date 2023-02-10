using Essentium3D.DesktopApps.Domain;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Hse240.TestHMI.Views;
using Essentium3D.Hse240.TestHMI.Models;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel : ViewModelBase, IDisposable
    {

        #region Notify Properties

        private Hse240gRPC _Printer;
        public Hse240gRPC Printer
        {
            get => _Printer;
            set => SetProperty(ref _Printer, value);
        }

        private string _Status;
        public string Status
        {
            get => _Status;
            set => SetProperty(ref _Status, value);
        }


        #endregion

        #region Menu    
        public ObservableCollection<MenuItem> Menu { get; } = new();

        public ObservableCollection<MenuItem> OptionsMenu { get; } = new();

        #endregion Menu



        public MainViewModel()
        {
            CreateMenuItems();


            //Initialize Commands
            _testCommand = new DelegateCommand(OnTestCommand, (object o) => true);
        }


        private void CreateMenuItems()
        {
            Status = "Initializing...";
            // Build the menus
            Menu.Add(new MenuItem()
            {
                Icon = new PackIconOcticons() { Kind = PackIconOcticonsKind.Dashboard },
                Label = "Initialize",
                NavigationType = typeof(InitializingPage),
                NavigationDestination = new Uri("Views/InitializingPage.xaml", UriKind.RelativeOrAbsolute)
            });
            Menu.Add(new MenuItem()
            {
                Icon = new PackIconOcticons() { Kind = PackIconOcticonsKind.Checklist },
                Label = "Machine Setup",
                NavigationType = typeof(MachineSetupPage),
                NavigationDestination = new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute)
            });
            Menu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.ToolboxSolid },
                Label = "Maintenance",
                NavigationType = typeof(MaintenancePage),
                NavigationDestination = new Uri("Views/MaintenancePage.xaml", UriKind.RelativeOrAbsolute)
            });
            Menu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.BriefcaseMedicalSolid },
                Label = "Recovery",
                NavigationType = typeof(RecoveryPage),
                NavigationDestination = new Uri("Views/RecoveryPage.xaml", UriKind.RelativeOrAbsolute)
            });

            OptionsMenu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.CogsSolid },
                Label = "Settings",
                NavigationType = typeof(SettingsPage),
                NavigationDestination = new Uri("Views/SettingsPage.xaml", UriKind.RelativeOrAbsolute)
            });
            OptionsMenu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.InfoCircleSolid },
                Label = "About",
                NavigationType = typeof(AboutPage),
                NavigationDestination = new Uri("Views/AboutPage.xaml", UriKind.RelativeOrAbsolute)
            });
        }

        public void Dispose()
        {
            
        }
    }
}
