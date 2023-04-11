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
using System.IO;
using MahApps.Metro.Controls.Dialogs;
using MahApps.Metro.Controls;
using Essentium3D.Hse240;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using static Essentium3D.Hse240.API.gRPC.PrintService;
using Essentium3D.Internal.Domain.Enums;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using Common;
using Common.GatedEvents;
using CommonApp;
using Model_gRPC_Event_Bridge;
using System.Threading;
using Essentium3D.Internal.Domain.Interfaces.Service;
using AutoMapper;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel : ViewModelBase, IDisposable
    {
        #region Notify Properties

        private Hse240gRPC _Printer;
        public Hse240gRPC _printer
        {
            get => _Printer;
            set => SetProperty(ref _Printer, value);
        }

        private String _VersionHMI;
        public String VersionHMI
        {
            get => _VersionHMI;
            set => SetProperty(ref _VersionHMI, value);
        }

        private string _Status;
        public string Status
        {
            get => _Status;
            set => SetProperty(ref _Status, value);
        }

        private MainState _StatusId;
        public MainState StatusId
        {
            get => _StatusId;
            set => SetProperty(ref _StatusId, value);
        }

        private string _SafetyStatus;
        public string SafetyStatus
        {
            get => _SafetyStatus;
            set => SetProperty(ref _SafetyStatus, value);
        }

        private double _PositionX;
        public double PositionX
        {
            get => _PositionX;
            set => SetProperty(ref _PositionX, value);
        }

        private void PositionXHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            PositionX = args.D;
        }

        private double _PositionY;
        public double PositionY
        {
            get => _PositionY;
            set => SetProperty(ref _PositionY, value);
        }

        private void PositionYHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            PositionY = args.D;
        }

        private double _PositionZ;
        public double PositionZ
        {
            get => _PositionZ;
            set => SetProperty(ref _PositionZ, value);
        }

        private void PositionZHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            PositionZ = args.D;
        }

        private double _PositionE;
        public double PositionE
        {
            get => _PositionE;
            set => SetProperty(ref _PositionE, value);
        }

        private void PositionEHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            PositionE = args.D;
        }

        private double _HTemperature;
        public double HTemperature
        {
            get => _HTemperature;
            set => SetProperty(ref _HTemperature, value);
        }

        private void HTemperatureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            HTemperature = args.D;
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


        private readonly GrpcChannel _channel = GrpcChannel.ForAddress("http://localhost:6203");
        private readonly StartupPrinterServiceClient _startupPrinterServiceClient;
        private readonly GeneralServiceClient _generalServiceClient;
        private readonly ResourceDictionary _resourceDictionary;
        private readonly MaintenanceServiceClient _maintenanceServiceClient;
        private readonly PrintServiceClient _printServiceClient;
        private readonly MaterialManagmentServiceClient _materialManagmentServiceclient;
        private readonly IDialogHostEncapsulate _dialogCoordinator;
        private readonly DialogResolver _dialogResolver;
        private readonly gRPCEventBridge _bridge;
        private readonly SynchronizationContext  _syncContext = SynchronizationContext.Current;
        private readonly IMapper _mapper;

        private bool _IsPrinterMaterialSetupConfigurationConfigured = false;
        

        public MainViewModel(IDialogHostEncapsulate dialogCoordinator, ResourceDictionary resourceDictionary, IMapper mapper
                             ,gRPCEventBridge bridge, bool RunTask = true)
        {
            System.Diagnostics.Debug.WriteLine($"mainViewModel");
            _mapper = mapper;
            if (bridge != null)
            {
                AppEvents.PositionX.Event += PositionXHandler;
                AppEvents.PositionY.Event += PositionYHandler;
                AppEvents.PositionZ.Event += PositionZHandler;
                AppEvents.PositionE.Event += PositionEHandler;
                AppEvents.HTemperature.Event += HTemperatureHandler;
            }

            //CreateMenuItems();
            CreateMenuItems();
            _dialogCoordinator = dialogCoordinator;
            _resourceDictionary = resourceDictionary;
            _dialogCoordinator = dialogCoordinator;
            _dialogResolver  = new DialogResolver(_resourceDictionary, this);

            //Initialize Commands
            _testCommand = new DelegateCommand(OnTestCommand, (object o) => true);
            _GoToGeneral = new DelegateCommand(OnGoToGeneral, (object o) => true);
            _ExitMaintenance = new DelegateCommand(OnExitMaintenance, (object o) => true);
            _openDoor = new DelegateCommand(OnOpenDoor, (object o) => true);
            _closeDoor = new DelegateCommand(OnCloseDoor, (object o) => true);
            
            ConfigureMachineSetupCommands();
            ConfigureBuildCommands();
            ConfigureInitializingCommands();
            ConfigureMaintenanceNozzleSwapCommands();

            //Initializa Dialogs
            _dialogPreviousSessionContent = _dialogResolver.Resolve("Dialog_ContinueConnectingOrMaintenance");

            ConfigureMachineSetupDialogs();
            ConfigureInitializingDialogs();

            if (RunTask)
            {
                //gRpc Client and Connection
                _startupPrinterServiceClient = new StartupPrinterServiceClient(_channel);
                _generalServiceClient = new GeneralServiceClient(_channel);
                _maintenanceServiceClient = new MaintenanceServiceClient(_channel);
                _printServiceClient = new PrintServiceClient(_channel);
                _materialManagmentServiceclient = new MaterialManagmentServiceClient(_channel);

                _bridge = bridge;
                _printer = new Hse240gRPC(_startupPrinterServiceClient, _bridge);
            }

            ConfigItems = new TreeView().Items;
            ConfigItems.Clear();

            

            VersionHMI = Assembly.GetExecutingAssembly().GetName().Version.ToString();


            //Set Default Path
            var configPath = @"C:\Essentium\ConfigurationFiles\ConfigurationFiles_HSE240";
            //Get FilePath and Versions
            if (Directory.Exists(configPath))
                AddDirectoryItems(configPath, ConfigItems);

            UpdateVersions();
                       
        }


        public MainViewModel(MaintenanceServiceClient maintenanceServiceClient, 
                             GeneralServiceClient generalServiceClient, 
                             StartupPrinterServiceClient startupPrinterServiceClient,
                             PrintServiceClient printServiceClient,
                             MaterialManagmentServiceClient materialManagmentServiceclient,
                             IDialogHostEncapsulate dialogCoordinator, 
                             ResourceDictionary resourceDictionary, 
                             gRPCEventBridge bridge,
                             IMapper maper)
        : this(dialogCoordinator, resourceDictionary, maper, bridge, false)
        {
            System.Diagnostics.Debug.WriteLine($"MainViewModelAlternate");
            _startupPrinterServiceClient = startupPrinterServiceClient;
            _generalServiceClient = generalServiceClient;
            _maintenanceServiceClient = maintenanceServiceClient;
            _printServiceClient = printServiceClient;
            _materialManagmentServiceclient = materialManagmentServiceclient;
        }


        public async Task ProcessStatus()
        {
            var statusStreeam = _startupPrinterServiceClient.StateChange(new Google.Protobuf.WellKnownTypes.Empty());
            while (await statusStreeam.ResponseStream.MoveNext())
            {
                var eventStatus = statusStreeam.ResponseStream.Current;
                Status = $"{(MainState)eventStatus.CurrentStatus}";
                StatusId= (MainState)eventStatus.CurrentStatus.Value;
                switch (StatusId)
                {
                    case MainState.STANDBY:
                        HandleStandByEvent();
                        break; 

                }

            }
        }

        #region Menu    
        public ObservableCollection<MenuItem> Menu { get; } = new();

        public ObservableCollection<MenuItem> OptionsMenu { get; } = new();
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
                //NavigationType = typeof(AboutPage),
                NavigationDestination = new Uri("Views/AboutPage.xaml", UriKind.RelativeOrAbsolute)
            });
        }

        public Frame navigationServiceEx { get; set; }

        #endregion Menu

        public void Dispose()
        {

        }

        public void HandleStandByEvent()
        {
            if (!_IsPrinterMaterialSetupConfigurationConfigured) {
                _syncContext.Post(delegate {
                    ShowStorePrinterMaterialSetupConfiguration();
                }, null);
            }
        }

    }
}
