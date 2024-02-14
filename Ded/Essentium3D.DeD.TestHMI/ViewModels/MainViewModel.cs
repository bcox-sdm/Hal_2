using Common;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.TestHMI.Views;
using Essentium3D.Internal.Domain.Enums;
using Common.Events;
using MahApps.Metro.IconPacks;
using MaterialDesignThemes.Wpf;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using Essentium3D.DeD.TestHMI.UserControls.Notifications;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Essentium3D.DeD.TestHMI.ViewModels
{
    public partial class MainViewModel : ViewModelBase, IDescribe, IDisposable, INotifyPropertyChanged
    {
        #region SubViewModels

        public AxisViewModel[] Axes { get; set; }
        public PrintingPageViewModel PrintingPageVM { get; set; }

        #endregion SubViewModels

        #region Notify Properties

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
            Logger.WriteDebug($"New State: {PrinterState} VM");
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
         
        private StatusWindow statusWindow;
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

        private int _SelectedCoupon = 0;
        public int SelectedCoupon 
        { 
            get { return _SelectedCoupon; }
            set
            {
                _SelectedCoupon = value;
                NotifyPropertyChanged();
            }
        }

        private int _LaserDuration = 0;
        public int LaserDuration 
        { 
            get { return _LaserDuration; }
            set
            {
                _LaserDuration = value;
                NotifyPropertyChanged();
            }
        }

        private void HseEventHandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            Guid id = Guid.NewGuid();
            bool TryRecover = args.ErrorCode != (1 << 1);
            bool AtLeastOneNotificationActive = false;
            var foundNotifications = Notifications.FindAll(x => x.Args.Model == args.Model && x.Args.ErrorCode == args.ErrorCode);
            var doActionStates = MainState.STANDBY | MainState.MAINTENANCE | MainState.RECOVERING;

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
                                //if (doActionStates.HasFlag(PrinterState))
                                //{
                                //    if (TryRecover)
                                //    {
                                //        await TryToRecoverSmallMethod(null);
                                //    }
                                //    await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
                                //}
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
                                if (doActionStates.HasFlag(PrinterState))
                                {
                                    //bdc await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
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
            NotifyPropertyChanged(nameof(Notifications));
        }

        private void removeNotification(Guid Id)
        {
            var to_Remove = Notifications.Where(x => x.Id == Id).FirstOrDefault();
            Notifications.Remove(to_Remove);
            var aux = Notifications.Select(D => D).ToList();
            Notifications = null; // force update
            Notifications = aux; // force update
        }

        private void HomingStatXHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            Axes[0].HomingStat = (HomingStatType)args.I;
        }

        private void HomingStatYHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            Axes[1].HomingStat = (HomingStatType)args.I;
        }

        private void HomingStatZHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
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

        #endregion

        private readonly ResourceDictionary _resourceDictionary;
        private readonly SynchronizationContext _syncContext = SynchronizationContext.Current;

        private bool _IsPrinterMaterialSetupConfigurationConfigured = false;

        public MainViewModel(bool RunTask = true)
        {
            System.Diagnostics.Debug.WriteLine($"mainViewModel");

            string[] AxisNames = Enum.GetNames(typeof(AxisID));
            Axes = new AxisViewModel[AxisNames.Length];
            for (int i = 0; i < AxisNames.Length; i++)
                Axes[i] = new AxisViewModel(AxisNames[i]);

            PrintingPageVM = new PrintingPageViewModel(RunTask);


            if (RunTask)                                     // Will be null if instantiated for unit tests
            {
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
                GatedEventBase.Subscribe(CommonEvents.MotionStatus, MotionStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.DisplayStatusWindow, DisplayStatusWindowHandler);
                GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);
                GatedEventBase.Subscribe(CommonEvents.SelectTab, SelectTabHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatX, HomingStatXHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatY, HomingStatYHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStatZ, HomingStatZHandler);
            }

            //CreateMenuItems();
            CreateMenuItems();

            ConfigItems = new TreeView().Items;
            ConfigItems.Clear();

            VersionHMI = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            //Set Default Path

            //Get FilePath and Versions
            // bdc UpdateVersions();

            MessageQueue = new SnackbarMessageQueue(TimeSpan.FromMinutes(1));
            MessageQueue.DiscardDuplicates = true;

            Notifications = new List<Notification>();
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
                Label = "Setup",
                NavigationType = typeof(MachineSetupPage),
                NavigationDestination = new Uri("Views/MachineSetupPage.xaml", UriKind.RelativeOrAbsolute)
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
