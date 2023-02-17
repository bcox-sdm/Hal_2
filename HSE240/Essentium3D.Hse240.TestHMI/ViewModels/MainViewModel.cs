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
using Grpc.Net.Client;
using Grpc.Core;
using System.Reflection;
using System.Windows.Input;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using System.Windows;
using System.Windows.Controls;
using Essentium3D.Hse240.API.gRPC;
using static Essentium3D.Hse240.API.gRPC.GeneralService;
using System.Text.Json.Nodes;
using System.Text.Json;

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


        private string _Versions;
        public string Versions
        {
            get => _Versions;
            set => SetProperty(ref _Versions, value);
        }


        private ItemCollection _ConfigItems;
        public ItemCollection ConfigItems
        {
            get => _ConfigItems;
            set => SetProperty(ref _ConfigItems, value);
        }
        #endregion

        #region Menu    
        public ObservableCollection<MenuItem> Menu { get; } = new();

        public ObservableCollection<MenuItem> OptionsMenu { get; } = new();

        #endregion Menu

        private readonly StartupPrinterServiceClient _startupPrinterServiceClient;
        private readonly GeneralServiceClient _generalServiceClient;
        private readonly GrpcChannel _channel = GrpcChannel.ForAddress("http://localhost:6203");

        
        public MainViewModel()
        {
            CreateMenuItems();
            

            //Initialize Commands
            _testCommand = new DelegateCommand(OnTestCommand, (object o) => true);
            _selectConfigFile = new DelegateCommand(OnSelectConfigFile, (object o) => true);
            _GoToGeneral = new DelegateCommand(OnGoToGeneral, (object o) => true);
            _ExitMaintenance = new DelegateCommand(OnExitMaintenance, (object o) => true);

            //gRpc Client and Connection
             _startupPrinterServiceClient = new StartupPrinterServiceClient(_channel);
            _generalServiceClient = new GeneralServiceClient(_channel);  

            //Test Versions
            Versions = "VERSIONS:\n" + $"Controller101: {new System.Version()}\n" + $"UserPrograms101: {new System.Version()}\n" + $"EssentiumFunction: {new System.Version()}\n" +
                $"IOBoard: {new System.Version()}\n" + $"FilamentBuffer: {new System.Version()}\n" + $"MaterialManager: {new System.Version()}\n" + $"HMI: {new System.Version()}\n";


            ConfigItems = new TreeView().Items;
            ConfigItems.Clear();
            AddDirectoryItems(@"C:\Essentium\ConfigurationFiles\ConfigurationFiles_HSE240", ConfigItems);

            Task.Run(async () => {
                await ProcessStatus();
            });
        }


        public MainViewModel(StartupPrinterServiceClient startupPrinterServiceClient) : this()
        {
            _startupPrinterServiceClient = startupPrinterServiceClient;
        }


        public async Task ProcessStatus() {
            var statusStreeam = _startupPrinterServiceClient.StateChange(new Google.Protobuf.WellKnownTypes.Empty());
            while (await statusStreeam.ResponseStream.MoveNext()) {
                var eventStatus = statusStreeam.ResponseStream.Current;
                string newStatus = string.Empty;
                //TODO: This Can Change a simpre mapping list or an Enum
                switch (eventStatus.CurrentStatus) {
                    case 3:
                        newStatus = "Connecting ...";
                        break;
                    case 5:
                        newStatus = "Enabling ...";
                        break;
                    case 6:
                        newStatus = "Commutating ...";
                        break;
                    case 7:
                        newStatus = "Homming ...";
                        break;
                }

                Status = newStatus; 
            }
        }

        public void Connect() {

            Task.Run(async () =>
            {
                try
                {
                    var result = await _startupPrinterServiceClient.ConnectAsync(new Google.Protobuf.WellKnownTypes.Empty());
                    var versions = await _generalServiceClient.GetVersionAsync(new Google.Protobuf.WellKnownTypes.Empty());
                    Versions = JsonSerializer.Serialize(versions);
                }
                catch(RpcException ex)
                {
                   var essentiumCode = ex.Trailers.Where(d=> d.Key== "EssentiumCode").Select(D=>int.Parse( D.Value)).FirstOrDefault();
                    switch (essentiumCode) {
                        case 70001:
                            //TODO : DIsplay error
                            break;
                        case 70002:
                            //TODO : DIsplay error and confirmation
                            break;
                    }

                }
            });

        }

        private void CantConnectAlreadyConnect() { }


        private void CantConnectErrorPreviousSession() { }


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

        #region Commands
        private ICommand _InitializeViewModelCommand;
        public ICommand InitializeViewModelCommand
        {
            get { return _InitializeViewModelCommand ?? (_InitializeViewModelCommand = new DelegateCommand(p => Connect(), o => true)); }
        }
        #endregion
    }
}
