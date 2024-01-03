using AutoMapper;
using Common;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.DesktopApps.Domain;
using static Essentium3D.Hse240.API.gRPC.GeneralService;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using static Essentium3D.Hse240.API.gRPC.PrintService;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using Essentium3D.Hse240.TestHMI.Views;
using Essentium3D.Hse240.TestHMI.Models;
using Essentium3D.Internal.Domain.Enums;
using Common.Events;
using Grpc.Core;
using Grpc.Net.Client;
using MahApps.Metro.IconPacks;
using MaterialDesignThemes.Wpf;
using Model_gRPC_Event_Bridge;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using Essentium3D.Hse240.TestHMI.UserControls.Notifications;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using static Essentium3D.Hse240.API.gRPC.RecoveryService;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel : DeviceBase, IDescribe, IDisposable, INotifyPropertyChanged
    {
        #region SubViewModels

        public AxisViewModel[] Axes { get; set; }
        public IOBoardViewModel IOBoardVM { get; set; }

        public CanisterStatusPageViewModel CanisterStateVM { get; set; } 
        public CanisterControlPageViewModel CanisterControlPageVM { get; set; }

        #endregion SubViewModels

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

        private string _PrinterStateStr;
        public string PrinterStateStr
        {
            get => _PrinterStateStr;
            set => SetProperty(ref _PrinterStateStr, value);
        }

        private MainState _PrinterState;
        public MainState PrinterState
        {
            get => _PrinterState;
            set => SetProperty(ref _PrinterState, value);
        }

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
            System.Diagnostics.Debug.WriteLine($"New State: {PrinterState} VM");
            PrinterStateStr = Args.PrinterState.ToString().Replace('_', ' ');
        }

        private string _SafetyStatus;
        public string SafetyStatus
        {
            get => _SafetyStatus;
            set => SetProperty(ref _SafetyStatus, value);
        }

        private void SafetyStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, SafetyStatusArgs Args)
        {
            SafetyStatus = Args.SafetyStatus.ToString();
        }

        private SnackbarMessageQueue _MessageQueue;
        public SnackbarMessageQueue MessageQueue
        {
            get => _MessageQueue;
            set => SetProperty(ref _MessageQueue, value);
        }

        private string _HseEventWarning;
        public string HseEventWarning
        {
            get => _HseEventWarning;
            set => SetProperty(ref _HseEventWarning, value);
        }

        private List<Notification> _Notifications;
        public List<Notification> Notifications
        {
            get => _Notifications;
            set => SetProperty(ref _Notifications, value);
        }

        private void HseEventWarningHandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs Args)
        {
            HseEventWarning = Args.Message;
            MessageQueue.Enqueue(Args);
        }

        private void ToolHeadRelayOnHandler(IDescribe Sender, GatedEventBase ThisEvent, IntBoolArgs Args)
        {
            if (PrinterMaterialSetupConfiguration is null)
                return;
            PrinterMaterialSetupConfiguration.ToolHeads[Args.I].RelayStatus = ConvertStatus(Args.B);
        }

        private string ConvertStatus(bool state)
        {
            return !state ? "Closed" : "Open";
        }

        private void SelectTabHandler(IDescribe Sender, GatedEventBase ThisEvent, SelectTabArgs Args)
        {
            SelectedIndex = (int)Args.TabToSelect;
        }

        private bool _ShowStatusWindow = false;
        public bool ShowStatusWindow
        {
            get { return _ShowStatusWindow; }
            set
            {
                if (statusWindow == null)
                {
                    statusWindow = new StatusWindow(this);
                }

                SetProperty(ref _ShowStatusWindow, value);

                if (_ShowStatusWindow)
                    statusWindow.Show();
                else
                    statusWindow.Hide();
            }
        }
         
        private bool _ShowCanisterStatusWindow = false;
        public bool ShowCanisterStatusWindow
        {
            get { return _ShowCanisterStatusWindow; }
            set
            {
                if (canisterStatusWindow == null)
                {
                    canisterStatusWindow = new CanisterStatus(this);
                    canisterStatusWindow.DataContext = CanisterStateVM;
                }

                SetProperty(ref _ShowCanisterStatusWindow, value);

                if (_ShowCanisterStatusWindow)
                    canisterStatusWindow.Show();
                else
                    canisterStatusWindow.Hide();
            }
        }

        private StatusWindow statusWindow;
        private CanisterStatus canisterStatusWindow;
        private void DisplayStatusWindowHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ShowStatusWindow = Args.B;
        }

        private string _HseEventCritical;
        public string HseEventCritical
        {
            get => _HseEventCritical;
            set => SetProperty(ref _HseEventCritical, value);
        }


        private void HandleCanisterInitialization(HseEventArgs args) {
            if ((args.ErrorCode == (1 << 28) || args.ErrorCode == (1 << 27)) && args.Model == ModelNames.SmartFeeder) {
                _syncContext.Post(delegate
                {
                    ShowStorePrinterMaterialSetupConfiguration();
                }, null);
            }
        }
        private void TriagedEventHandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            Guid id = Guid.NewGuid();
            bool TryRecover = args.ErrorCode != (1 << 1);
            bool AtLeastOneNotificationActive = false;
            var foundNotifications = Notifications.FindAll(x => x.Args.Model == args.Model && x.Args.ErrorCode == args.ErrorCode);
            var doActionStates = new List<MainState>() {
                                                            MainState.STANDBY,
                                                            MainState.MAINTENANCE,
                                                            MainState.RECOVERING
                                                        };


            HandleCanisterInitialization(args);
            switch (args.Severity)
            {
                case ErrorSeverity.ResolveError:
                    foreach (Notification thisNotification in foundNotifications)
                    {
                        thisNotification.Resolved = true;
                    }
                        
                    HseEventCritical = "";
                    break;
                case ErrorSeverity.Critical:
                    foreach (Notification thisNotification in foundNotifications)
                        AtLeastOneNotificationActive |= !thisNotification.ActionTaken;
                    if (!AtLeastOneNotificationActive)
                    {
                        Notifications.Add(new Notification()
                        {
                            Id = id,
                            Args = args,
                            Action = async () =>
                            {
                                if (doActionStates.Contains(PrinterState))
                                {
                                    if (TryRecover)
                                    {
                                        await TryToRecoverSmallMethod(null);
                                    }
                                    await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
                                }
                            },
                            Dismiss = () => { removeNotification(id); }
                        });
                    }
                    HseEventCritical = args.Message;
                    SelectedIndex = (int)Tabs.Recovery;
                    break;
                case ErrorSeverity.NonCritical:
                    foreach (Notification thisNotification in foundNotifications)
                        AtLeastOneNotificationActive |= !thisNotification.ActionTaken;
                    if (!AtLeastOneNotificationActive)
                    {
                        Notifications.Add(new Notification()
                        {
                            Id = id,
                            Args = args,
                            Action = async () =>
                            {
                                if (doActionStates.Contains(PrinterState))
                                {
                                    await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
                                }
                            },
                            Dismiss = () => { removeNotification(id); }
                        });
                    }
                    break;
                default:
                    foreach (Notification thisNotification in foundNotifications)
                        AtLeastOneNotificationActive |= !thisNotification.ActionTaken;
                    if (!AtLeastOneNotificationActive)
                    {
                        Notifications.Add(new Notification()
                        {
                            Id = id,
                            Args = args,
                            Action = () =>
                            {
                                
                            },
                            Dismiss = () => { removeNotification(id); }
                        });
                    }
                    HseEventCritical = args.Message;
                    break;

            }
            var aux = Notifications.Select(D => D).ToList();
            Notifications = null; // force update
            Notifications = aux; // force update
            //OnPropertyChanged("Notifications");

        }

        private void removeNotification(Guid Id)
        {
            var to_Remove = Notifications.Where(x => x.Id == Id).FirstOrDefault();
            Notifications.Remove(to_Remove);
            var aux = Notifications.Select(D => D).ToList();
            Notifications = null; // force update
            Notifications = aux; // force update
        }

        private void CanisterStatusHandler(IDescribe Sender, GatedEventBase Event, IntIntArgs args)
        {
            if (_PrinterMaterialSetupConfiguration is null)
            {
                return;
            }
            int toolHead = args.I / 2;
            int CanisterId = args.I - (toolHead * 2);
            _PrinterMaterialSetupConfiguration.ToolHeads[toolHead].Canisters[CanisterId].Status = ((CanisterState)args.I2).ToString();


        }

        private void HomingStatXHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            if (_PrinterMaterialSetupConfiguration is null)
            {
                return;
            }
            Axes[0].HomingStat = (HomingStatType)args.I;
        }

        private void HomingStatYHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            if (_PrinterMaterialSetupConfiguration is null)
            {
                return;
            }
            Axes[1].HomingStat = (HomingStatType)args.I;
        }

        private void HomingStatZHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            if (_PrinterMaterialSetupConfiguration is null)
            {
                return;
            }
            Axes[2].HomingStat = (HomingStatType)args.I;
        }

        private void PositionHandler(IDescribe Sender, GatedEventBase Event, IntDoubleArgs args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
                Axes[args.I].Position = args.D;
        }

        private void PositionErrorHandler(IDescribe Sender, GatedEventBase Event, IntDoubleArgs args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
                Axes[args.I].PositionError = args.D;
        }

        private void VelocityHandler(IDescribe Sender, GatedEventBase Event, IntDoubleArgs args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
                Axes[args.I].Velocity = args.D;
        }

        private void CurrentHandler(IDescribe Sender, GatedEventBase Event, IntDoubleArgs args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
                Axes[args.I].Current = args.D;
        }

        private void MotorOnHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].MotorOn = args.I2 == 1;
                Axes[args.I].MotorOnStr = args.S;
            }
        }

        private void ControllerFaultHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].FaultStr = args.S;
                Axes[args.I].FaultLongStr = args.S2;
            }
        }

        private void StatusRegisterHandler(IDescribe Sender, GatedEventBase Event, IntIntArgs args)
        {
            if (args is null)
            {
                return;
            }
            if (args.I >= 0 && args.I < Axes.Length)
            {
                try
                {
                    StatReg StatusValue = (StatReg)args.I2;
                    Axes[args.I].ProcessStatusRegister(StatusValue);
                }
                catch
                {
                    // todo handle more appropriately
                    throw new NotImplementedException($"Status Value: {args.I2} not defined");
                }
            }
        }

        private void MotionReasonHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].MotionReasonStr = args.S;
                Axes[args.I].MotionReasonLongStr = args.S2;
            }
        }

        private void MotionStatusHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].MotionStatusStr = args.S;
                Axes[args.I].MotionStatusLongStr = args.S2;
            }
        }

        private void MapTypeHandler(IDescribe Sender, GatedEventBase Event, IntIntArgs args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].ErrorMap = (MapType)args.I2;
            }
        }

        private void H0TemperatureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Axes[(int)AxisID.H0].Temperature = args.D;
        }

        private void H1TemperatureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Axes[(int)AxisID.H1].Temperature = args.D;
        }

        private void H0TargetTemperatureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Axes[(int)AxisID.H0].TargetTemperature = args.D;
        }

        private void H1TargetTemperatureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Axes[(int)AxisID.H1].TargetTemperature = args.D;
        }

        private void PartFanEnableHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
            {
                Axes[args.I].PartFanEnableStr = args.S;
            }
        }

        private void H0PartFanDutyHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            Axes[(int)AxisID.H0].PartFanDuty = args.I;
        }

        private void H1PartFan1DutyHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            Axes[(int)AxisID.H1].PartFanDuty = args.I;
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

        #region Commands

        public ICommand AbortCommand => _AbortCommand;
        private DelegateCommand _AbortCommand;

        #endregion

        private readonly GrpcChannel _channel = GrpcChannel.ForAddress("http://localhost:6203");
        private readonly StartupPrinterServiceClient _startupPrinterServiceClient;
        private readonly GeneralServiceClient _generalServiceClient;
        private readonly ResourceDictionary _resourceDictionary;
        private readonly MaintenanceServiceClient _maintenanceServiceClient;
        private readonly PrintServiceClient _printServiceClient;
        private readonly MaterialManagmentServiceClient _materialManagmentServiceclient;
        private readonly AdvanceServiceClient _advanceServiceClient;
        private readonly IDialogHostEncapsulate _dialogCoordinator;
        private readonly DialogResolver _dialogResolver;
        private readonly gRPCEventBridge _bridge;
        private readonly SynchronizationContext _syncContext = SynchronizationContext.Current;
        private readonly IMapper _mapper;
        private readonly RecoveryServiceClient _recoveryserviceClient;

#if DEBUG
        private static string configPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\\Essentium\\"; // Use Main repository during debugging.  Config files are in repository
#else
        private static string configPath = @"..\MachineConfiguration\"; 
#endif

        private bool _IsPrinterMaterialSetupConfigurationConfigured = false;


        public MainViewModel(IDialogHostEncapsulate dialogCoordinator, ResourceDictionary resourceDictionary
                            , IMapper mapper
                            , gRPCEventBridge bridge
                            , bool RunTask = true)
        {
            System.Diagnostics.Debug.WriteLine($"mainViewModel");
            _mapper = mapper;

            string[] AxisNames = Enum.GetNames(typeof(AxisID));
            Axes = new AxisViewModel[AxisNames.Length];
            for (int i = 0; i < AxisNames.Length; i++)
                Axes[i] = new AxisViewModel(AxisNames[i]);


            if (bridge != null)                                     // Will be null if instantiated for unit tests
            {
                IOBoardVM = new IOBoardViewModel(_channel);
                CanisterStateVM = new CanisterStatusPageViewModel();
                GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
                GatedEventBase.Subscribe(CommonEvents.SafetyStatus, SafetyStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.Position, PositionHandler);
                GatedEventBase.Subscribe(CommonEvents.Velocity, VelocityHandler);
                GatedEventBase.Subscribe(CommonEvents.Current, CurrentHandler);
                GatedEventBase.Subscribe(CommonEvents.PositionError, PositionErrorHandler);
                GatedEventBase.Subscribe(CommonEvents.MotorOn, MotorOnHandler);
                GatedEventBase.Subscribe(CommonEvents.ControllerFault, ControllerFaultHandler);
                GatedEventBase.Subscribe(CommonEvents.StatusRegister, StatusRegisterHandler);
                GatedEventBase.Subscribe(CommonEvents.MotionReason, MotionReasonHandler);
                GatedEventBase.Subscribe(CommonEvents.MapType, MapTypeHandler);
                GatedEventBase.Subscribe(CommonEvents.MotionStatus, MotionStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.H0Temperature, H0TemperatureHandler);
                GatedEventBase.Subscribe(CommonEvents.H1Temperature, H1TemperatureHandler);
                GatedEventBase.Subscribe(CommonEvents.H0TargetTemperature, H0TargetTemperatureHandler);
                GatedEventBase.Subscribe(CommonEvents.H1TargetTemperature, H1TargetTemperatureHandler);
                GatedEventBase.Subscribe(CommonEvents.PartFanEnable, PartFanEnableHandler);
                GatedEventBase.Subscribe(CommonEvents.H0PartFanDuty, H0PartFanDutyHandler);
                GatedEventBase.Subscribe(CommonEvents.H1PartFanDuty, H1PartFan1DutyHandler);
                GatedEventBase.Subscribe(CommonEvents.TriagedEvent, TriagedEventHandler);
                GatedEventBase.Subscribe(CommonEvents.DisplayStatusWindow, DisplayStatusWindowHandler);
                GatedEventBase.Subscribe(CommonEvents.SelectTab, SelectTabHandler);
                GatedEventBase.Subscribe(CommonEvents.ToolHeadRelayOn, ToolHeadRelayOnHandler);
                GatedEventBase.Subscribe(CommonEvents.CanisterStatus, CanisterStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatX, HomingStatXHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatY, HomingStatYHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatZ, HomingStatZHandler);
                SubscribeAdvanceDataEvents();
            }

            //CreateMenuItems();
            CreateMenuItems();
            _dialogCoordinator = dialogCoordinator;
            _resourceDictionary = resourceDictionary;
            _dialogCoordinator = dialogCoordinator;
            _dialogResolver = new DialogResolver(_resourceDictionary, this);

            //Initialize Commands
            _testCommand = new DelegateCommand(OnTestCommand, (object o) => true);
            _GoToGeneral = new DelegateCommand(OnGoToGeneral, (object o) => true);
            _ExitMaintenance = new DelegateCommand(OnExitMaintenance, (object o) => true);
            _openDoor = new DelegateCommand(OnOpenDoor, (object o) => true);
            _closeDoor = new DelegateCommand(OnCloseDoor, (object o) => true);
            _AbortCommand = new DelegateCommand(async p => await Abort(p), (object o) => true);

            ConfigureMachineSetupCommands();
            ConfigureBuildCommands();
            ConfigureInitializingCommands();
            ConfigureMaintenanceNozzleSwapCommands();
            ConfigureMaintenanceCommands();
            ConfigureMaintenanceReplaceSpoolommands();
            ConfigureRecoveryCommands();
            ConfigurAdvanceCommands();

            //Initializa Dialogs
            _dialogPreviousSessionContent = _dialogResolver.Resolve("Dialog_ContinueConnectingOrMaintenance");

            ConfigureMachineSetupDialogs();
            ConfigureInitializingDialogs();
            ConfigureMaintenanceDialogs();

            if (RunTask)
            {
                //gRpc Client and Connection
                _startupPrinterServiceClient = new StartupPrinterServiceClient(_channel);
                _generalServiceClient = new GeneralServiceClient(_channel);
                _maintenanceServiceClient = new MaintenanceServiceClient(_channel);
                _printServiceClient = new PrintServiceClient(_channel);
                _materialManagmentServiceclient = new MaterialManagmentServiceClient(_channel);
                _recoveryserviceClient = new RecoveryServiceClient(_channel);
                _advanceServiceClient = new AdvanceServiceClient(_channel);

                _bridge = bridge;
                _printer = new Hse240gRPC(_startupPrinterServiceClient, _bridge);

                if(bridge != null)
                {
                    CanisterControlPageVM = new CanisterControlPageViewModel(_advanceServiceClient);
                }
            }

           

            ConfigItems = new TreeView().Items;
            ConfigItems.Clear();

            VersionHMI = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            //Set Default Path

       

            //Get FilePath and Versions
            if (Directory.Exists(configPath))
                AddDirectoryItems(configPath, ConfigItems);

            UpdateVersions();

            MessageQueue = new SnackbarMessageQueue(TimeSpan.FromMinutes(1));
            MessageQueue.DiscardDuplicates = true;

            Notifications = new List<Notification>();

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
                PrinterStateStr = ((MainState)(eventStatus.CurrentStatus ?? (int)MainState.UNKNOWN)).ToString().Replace('_', ' ');
                PrinterState = (MainState)(eventStatus.CurrentStatus ?? (int)MainState.UNKNOWN);
                HidePrintingSectionsValues(PrinterState);
                EnableCalibrateButtonsPerState(PrinterState);
                switch (PrinterState)
                {
                    case MainState.STANDBY:
                        HandleStandByEvent();
                        break;
                    case MainState.RECOVERING:
                        HandleRecoveryEvent();
                        break;
                    case MainState.PAUSED:
                        HandlePauseEvent();
                        break;
                    case MainState.PRINTING:
                        //Try To reconect stream of printing ins case doesnt exist
                        StartPrint(null);
                        break;
                    case MainState.POSTPRINTING:
                        HandlePostPrintEvent();
                        break;

                }
            }
        }

        private int _SelectedIndex = (int)Tabs.InitializingPage;
        public int SelectedIndex
        {
            get => _SelectedIndex;
            set => SetProperty(ref _SelectedIndex, value);
        }


        #region Menu    
        public ObservableCollection<MenuItem> Menu { get; } = new();

        public ObservableCollection<MenuItem> OptionsMenu { get; } = new();
        private void CreateMenuItems()
        {
            PrinterStateStr = "Initializing...";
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
                Icon = new PackIconOcticons() { Kind = PackIconOcticonsKind.File },
                Label = "Select File",
                NavigationType = typeof(MachineSetupPage),
                NavigationDestination = new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute)
            });
            Menu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.ToolboxSolid },
                Label = "Setup",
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

        #region IDescribe

        public string Describe(string Preface = "") { return "TestHMI"; }

        #endregion

        public void Dispose()
        {

        }

        public void HandleStandByEvent()
        {
            if (!_IsPrinterMaterialSetupConfigurationConfigured)
            {
                //_maintenanceServiceClient.InitializeCanisters(new Google.Protobuf.WellKnownTypes.Empty());
                //_syncContext.Post(delegate
                //{
                //    ShowStorePrinterMaterialSetupConfiguration();
                //}, null);
            }
        }

        public void HandleRecoveryEvent()
        {
            printStream?.Dispose();
            printStream = null;
            _syncContext.Post(delegate
            {
                this.navigationServiceEx.Navigate(new Uri("Views/RecoveryPage.xaml", UriKind.RelativeOrAbsolute));
            }, null);
        }

        public void HandlePauseEvent()
        {
            ShowCancelAndResume = Visibility.Visible;

        }

        public void HandlePostPrintEvent()
        {
            ShowPauseSecction = Visibility.Collapsed;

            string message = CurrentLine >= TotalLines ? $"Print Completed Successfully" : $"Print Cancelled";
            var args = new HseEventArgs(ErrorSeverity.Information, (1 << 0), ModelNames.NoName, message);
            CommonEvents.Processor.AddTask(HseEventArgs.Task(this, args));
        }

        public async Task Abort(object obj)
        {
            await _printServiceClient.AbortAsync(new Google.Protobuf.WellKnownTypes.Empty());
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                return true;
            }
            return false;
        }

    }
}
