using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.TestHMI.Views;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.DeD.TestHMI.UserControls.Notifications;
using MahApps.Metro.IconPacks;
using MaterialDesignThemes.Wpf;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

using Logger = Common.Logger;

namespace Essentium3D.DeD.TestHMI.ViewModels
{
    public partial class MainViewModel : Common.ViewModelBase, IDescribe, IDisposable, INotifyPropertyChanged
    {
        #region SubViewModels

        public AxisViewModel[] Axes { get; set; }
        public PrintingPageViewModel PrintingPageVM { get; set; }

        #endregion SubViewModels

        private readonly ResourceDictionary _resourceDictionary;
        private readonly SynchronizationContext _syncContext = SynchronizationContext.Current;

        Dispatcher GUIDispatcher;

        public MainViewModel(bool RunTask = true)
        {
            System.Diagnostics.Debug.WriteLine($"mainViewModel");

            GUIDispatcher = Dispatcher.CurrentDispatcher;

            string[] AxisNames = Enum.GetNames(typeof(AxisID));
            Axes = new AxisViewModel[AxisNames.Length];
            for (int i = 0; i < AxisNames.Length; i++)
                Axes[i] = new AxisViewModel(AxisNames[i]);

            PrintingPageVM = new PrintingPageViewModel(RunTask);


            if (RunTask)                                     // Will be null if instantiated for unit tests
            {
                GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
                GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
                GatedEventBase.Subscribe(CommonEvents.SelectTab, SelectTabHandler);
                GatedEventBase.Subscribe(CommonEvents.DisplayStatusWindow, DisplayStatusWindowHandler);
                GatedEventBase.Subscribe(CommonEvents.SafetyStatus, SafetyStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);
                GatedEventBase.Subscribe(AppEvents.CouponSize, CouponSizeHandler);
                GatedEventBase.Subscribe(AppEvents.SelectOrigin, SelectOriginHandler);
                GatedEventBase.Subscribe(AppEvents.OriginX, OriginXHandler);
                GatedEventBase.Subscribe(AppEvents.OriginY, OriginYHandler);
                GatedEventBase.Subscribe(AppEvents.HeightDiff, HeightDiffHandler);
                GatedEventBase.Subscribe(AppEvents.FinalPartHeight, FinalPartHeightHandler);
                GatedEventBase.Subscribe(AppEvents.ActualPartHeight, ActualPartHeightHandler);
                GatedEventBase.Subscribe(AppEvents.DesignPartHeight, DesignPartHeightHandler);
                GatedEventBase.Subscribe(AppEvents.WorkingDistance, WorkingDistanceHandler);
                GatedEventBase.Subscribe(AppEvents.Print, PrintHandler);
                GatedEventBase.Subscribe(AppEvents.CurrentLayer, CurrentLayerHandler);
                GatedEventBase.Subscribe(AppEvents.NormalXYSpeed, NormalXYSpeedHandler);
                GatedEventBase.Subscribe(AppEvents.SlowXYSpeed, SlowXYSpeedHandler);
                GatedEventBase.Subscribe(AppEvents.NormalZSpeed, NormalZSpeedHandler);
                GatedEventBase.Subscribe(AppEvents.SlowZSpeed, SlowZSpeedHandler);
                GatedEventBase.Subscribe(AppEvents.NormalESpeed, NormalESpeedHandler);
                GatedEventBase.Subscribe(AppEvents.SlowESpeed, SlowESpeedHandler);
                GatedEventBase.Subscribe(AppEvents.SelectFileResponse, SelectFileResponseHandler);
                GatedEventBase.Subscribe(AppEvents.LevelHeight1, LevelHeight1Handler);
                GatedEventBase.Subscribe(AppEvents.LevelHeight2, LevelHeight2Handler);
                GatedEventBase.Subscribe(AppEvents.LevelHeight3, LevelHeight3Handler);
                GatedEventBase.Subscribe(AppEvents.MaxLaserPower, MaxLaserPowerHandler);
                GatedEventBase.Subscribe(AppEvents.LaserEnabled, LaserEnableHandler);
                GatedEventBase.Subscribe(AppEvents.LaserAimingOn, LaserAimingHandler);
                GatedEventBase.Subscribe(AppEvents.PowerCalSlope, PowerCalSlopeHandler);
                GatedEventBase.Subscribe(AppEvents.PowerCalYIntercept, PowerCalYInterceptHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);
                GatedEventBase.Subscribe(AppEvents.PartHeightSensorZOffset, PartHeightSensorZOffsetHandler);
                GatedEventBase.Subscribe(CommonEvents.Position, PositionHandler);
                GatedEventBase.Subscribe(CommonEvents.PositionError, PositionErrorHandler);
                GatedEventBase.Subscribe(CommonEvents.Velocity, VelocityHandler);
                GatedEventBase.Subscribe(CommonEvents.Current, CurrentHandler);
                GatedEventBase.Subscribe(CommonEvents.MotorOn, MotorOnHandler);
                GatedEventBase.Subscribe(CommonEvents.ControllerFault, ControllerFaultHandler);
                GatedEventBase.Subscribe(CommonEvents.StatusRegister, StatusRegisterHandler);
                GatedEventBase.Subscribe(CommonEvents.HomingStat, HomingStatHandler);
                GatedEventBase.Subscribe(AppEvents.Z2OffsetFromHome, Z2OffsetFromHomeHandler);
                GatedEventBase.Subscribe(AppEvents.Z3OffsetFromHome, Z3OffsetFromHomeHandler);
                GatedEventBase.Subscribe(CommonEvents.MotionReason, MotionReasonHandler);
                GatedEventBase.Subscribe(CommonEvents.MotionStatus, MotionStatusHandler);
                GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
                GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
                GatedEventBase.Subscribe(AppEvents.WireInContact, WireInContactHandler);
                GatedEventBase.Subscribe(AppEvents.LaserWarning, LaserWarningHandler);
                GatedEventBase.Subscribe(AppEvents.LaserError, LaserErrorHandler);
                GatedEventBase.Subscribe(AppEvents.LaserStatus, LaserStatusHandler);
                GatedEventBase.Subscribe(AppEvents.InnerAnteDoorOpen, InnerAnteDoorOpenHandler);
                GatedEventBase.Subscribe(AppEvents.OuterAnteDoorOpen, OuterAnteDoorOpenHandler);
                GatedEventBase.Subscribe(AppEvents.GlovePortOpen, GlovePortOpenHandler);
                GatedEventBase.Subscribe(AppEvents.MainDoorOpen, MainDoorOpenHandler);
                GatedEventBase.Subscribe(AppEvents.SystemUnsafe, SystemUnsafeHandler);
                GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
                GatedEventBase.Subscribe(CommonEvents.EnableDataLogging, EnableDataLoggingHandler);
                GatedEventBase.Subscribe(AppEvents.GasSamplingOn, GasSamplingOnHandler);
                GatedEventBase.Subscribe(AppEvents.InnerAnteDoorLockRelease, InnerAnteDoorLockReleaseHandler);
                GatedEventBase.Subscribe(AppEvents.OuterAnteDoorLockRelease, OuterAnteDoorLockReleaseHandler);
                GatedEventBase.Subscribe(AppEvents.MainDoorLockRelease, MainDoorLockReleaseHandler);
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


            Notifications = new ObservableCollection<Notification>();

            InitSetupPage();
            InitMovementControl();
            InitRecoverPage();
            InitMaintenanceTab();
        }

        private int _SelectedIndex = (int)Tabs.InitializingPage;
        public int SelectedIndex
        {
            get => _SelectedIndex;
            set => SetProperty(ref _SelectedIndex, value);
        }


        #region Menu 

        public Frame navigationServiceEx { get; set; }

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

        #endregion Menu

        #region Main Form Properties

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

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.CouponType, new IntArgs() { I = SelectedCoupon }));
        }

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
            Logger.WriteDebug($"Printer State: {PrinterState}");
            PrinterStateStr = AttributeHelpers.GetAttributesForEnum(Args.PrinterState);

            if (Args.PrinterState == MainState.PAUSED)
            {
                ShowCancelAndResume = Visibility.Visible;
            }
            else
            {
                ShowCancelAndResume = Visibility.Collapsed;
            }

            if (Args.PrinterState == MainState.PRINTING)
            {
                ShowPause = Visibility.Visible;
            }
            else
            {
                ShowPause = Visibility.Collapsed;
            }

            if (Args.PrinterState == MainState.PRINTING || Args.PrinterState == MainState.PAUSED || Args.PrinterState == MainState.PAUSING)
            {
                ShowPauseSecction = Visibility.Visible;
                ShowPrintProgress = Visibility.Visible;
                ShowPrintingTime = Visibility.Visible;
                ShowFileProgress = Visibility.Visible;
            }
            else
            {
                ShowPauseSecction = Visibility.Collapsed;
                ShowFileProgress = Visibility.Collapsed;
            }

            BeginPrintEnabled = Args.PrinterState == MainState.STANDBY;
        }

        private ObservableCollection<Notification> _Notifications;
        public ObservableCollection<Notification> Notifications
        {
            get => _Notifications;
            set => SetProperty(ref _Notifications, value);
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

        private const MainState doActionStates = MainState.STANDBY | MainState.MAINTENANCE | MainState.RECOVERING;
        private void HseEventHandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            GUIDispatcher.Invoke(() =>
            {
                Guid id = Guid.NewGuid();
                bool TryRecover = args.ErrorCode != (1 << 1);
                bool AtLeastOneNotificationActive = false;
                // need lock here
                ObservableCollection<Notification> foundNotifications = new ObservableCollection<Notification>();
                foreach (Notification x in Notifications)
                    if (x.Args.Model == args.Model && x.Args.ErrorCode == args.ErrorCode)
                        foundNotifications.Add(x);

                ObservableCollection<Notification> aux = new ObservableCollection<Notification>();
                for (int i = 0; i < Notifications.Count; i++)
                    aux.Add(Notifications[i]);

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
                            aux.Add(new Notification()
                            {
                                Id = id,
                                Args = args,
                                //Action = async () =>
                                //{
                                //    //if (doActionStates.HasFlag(PrinterState))
                                //    //{
                                //    //    if (TryRecover)
                                //    //    {
                                //    //        await TryToRecoverSmallMethod(null);
                                //    //    }
                                //    //    await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
                                //    //}
                                //},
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
                            aux.Add(new Notification()
                            {
                                Id = id,
                                Args = args,
                                //Action = async () =>
                                //{
                                    //if (doActionStates.HasFlag(PrinterState))
                                    //{
                                    //    //bdc await _recoveryserviceClient.ResetAxesAsync(new Google.Protobuf.WellKnownTypes.Empty());
                                    //}
                                //},
                                Dismiss = () => { removeNotification(id); }
                            });
                        }
                        break;
                    default:
                        foreach (Notification thisNotification in foundNotifications)
                            AtLeastOneNotificationActive |= !thisNotification.ActionTaken;
                        if (!AtLeastOneNotificationActive)
                        {
                            aux.Add(new Notification()
                            {
                                Id = id,
                                Args = args,
                                //Action = () =>
                                //{
                                //},
                                Dismiss = () => { removeNotification(id); }
                            });
                        }
                        HseEventCritical = args.Message;
                        break;

                }
                Notifications = aux; // force update
                NotifyPropertyChanged(nameof(Notifications));
            });
        }

        private void removeNotification(Guid Id)
        {
            GUIDispatcher.Invoke(() =>
            {
                var to_Remove = Notifications.Where(x => x.Id == Id).FirstOrDefault();
                if (to_Remove != null)
                {
                    ObservableCollection<Notification> aux = new ObservableCollection<Notification>();
                    for (int i = 0; i < Notifications.Count; i++)
                        if (Notifications[i] != to_Remove)
                            aux.Add(Notifications[i]);
                    Notifications = aux; // force update
                    NotifyPropertyChanged(nameof(Notifications));
                }
            });
        }

        #endregion Main Form Properties

        #region Recovery Tab

        private string _HseEventWarning;
        public string HseEventWarning
        {
            get => _HseEventWarning;
            set => SetProperty(ref _HseEventWarning, value);
        }

        private string _HseEventCritical;
        public string HseEventCritical
        {
            get => _HseEventCritical;
            set => SetProperty(ref _HseEventCritical, value);
        }

        public ICommand Recover { get; set; }

        private void InitRecoverPage()
        {
            Recover = new DelegateCommand(RecoverHandler, (object o) => isEnableRecoveryButton);
        }

        private bool _isEnableRecoveryButton = true;
        public bool isEnableRecoveryButton
        {
            get => _isEnableRecoveryButton;
            set => SetProperty(ref _isEnableRecoveryButton, value);
        }

        private void RecoverHandler(Object obj)
        {
            isEnableRecoveryButton = false;
            EnableMovement = false;
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.RecoverAxes, null));
            EnableMovement = true;
            isEnableRecoveryButton = true;
        }

        #endregion Recovery Tab

        #region Setup Tab

        private CouponTypes _SelectedCoupon = CouponTypes.Pipe;
        public int SelectedCouponIdx
        {
            get => (int)_SelectedCoupon - 1;
            set
            {
                var newValue = (CouponTypes)(value + 1);
                if (newValue != _SelectedCoupon)
                {
                    OriginSelected = -1;
                    _SelectedCoupon = newValue;
                    NotifyPropertyChanged();
                    CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.CouponType, new IntArgs() { I = SelectedCoupon }));
                }
            }
        }
        public int SelectedCoupon => (int)_SelectedCoupon;

        public ICommand SetLimitButton1_Click { get; set; }
        public ICommand SetLimitButton2_Click { get; set; }
        public ICommand SetLimitButton3_Click { get; set; }
        public ICommand SetOrigin { get; set; }
        public ICommand MeasureCoupon { get; set; }
        public ICommand MoveToOrigin { get; set; }
        public ICommand DryRun { get; set; }

        private void InitSetupPage()
        {
            SetLimitButton1_Click = new DelegateCommand(SetLimitButton1_ClickHandler, (object o) => EnableMovement);
            SetLimitButton2_Click = new DelegateCommand(SetLimitButton2_ClickHandler, (object o) => EnableMovement);
            SetLimitButton3_Click = new DelegateCommand(SetLimitButton3_ClickHandler, (object o) => EnableMovement);
            SetOrigin = new DelegateCommand(SetOriginHandler, (object o) => EnableMovement);
            MeasureCoupon = new DelegateCommand(MeasureCouponHandler,  (object o) => EnableMovement);
            MoveToOrigin = new DelegateCommand(MoveToOriginHandler,  (object o) => EnableMovement);
            DryRun = new DelegateCommand(DryRunHandler,  (object o) => EnableMovement);
        }

        private void SetLimitButton1_ClickHandler(object obj)
        {
            EnableMovement = false;
            OriginSelected = -1;
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SetLimitButton1, new DoubleArgs() { D = SetLimitValue() },
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void SetLimitButton2_ClickHandler(object obj)
        {
            EnableMovement = false;
            OriginSelected = -1;
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SetLimitButton2, new DoubleArgs() { D = SetLimitValue() },
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void SetLimitButton3_ClickHandler(object obj)
        {
            EnableMovement = false;
            OriginSelected = -1;
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SetLimitButton3, new DoubleArgs() { D = SetLimitValue() },
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private double SetLimitValue()
        {
            switch (_SelectedCoupon)
            {
                case CouponTypes.Pipe:
                    return RoundCouponWallThickness;
                case CouponTypes.PlateEdge:
                    return CouponPlateThickness;
                default:
                    return 0;
            }
        }

        public double CouponSize { get; set; }
        private void CouponSizeHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            CouponSize = args.D;
            NotifyPropertyChanged(nameof(CouponSize));
        }

        private int _OriginSelected = -1;
        public int OriginSelected
        {
            get => _OriginSelected;
            set => SetProperty(ref _OriginSelected, value);
        }

        private void SetOriginHandler(object obj)
        {
            if (int.TryParse((string)obj, out int desired))
            {
                EnableMovement = false;
                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.SelectOrigin, new IntArgs() { I = desired },
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
            }
        }

        /// <summary>
        /// Records which orgin was selected
        /// 
        /// Note if operation is not successful, a -1 will be send back here and it will unselect all origin options
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="thisEvent"></param>
        /// <param name="Args"></param>
        private void SelectOriginHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs Args)
        {
            if (sender != this)
            {
                OriginSelected = Args.I;
            }
        }

        public string OriginStr => $"{OriginX:F3}, {OriginY:F3}";
        public double _OriginX;
        public double OriginX
        {
            get => _OriginX;
            set
            {
                SetProperty(ref _OriginX, value);
                NotifyPropertyChanged(nameof(OriginStr));
            }
        }

        private void OriginXHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            OriginX = Args.D;
        }

        public double _OriginY;
        public double OriginY
        {
            get => _OriginY;
            set
            {
                SetProperty(ref _OriginY, value);
                NotifyPropertyChanged(nameof(OriginStr));
            }
        }

        private void OriginYHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            OriginY = Args.D;
        }

        private double _RoundCouponWallThickness = 3.0;             // default
        public double RoundCouponWallThickness
        {
            get => _RoundCouponWallThickness;
            set => SetProperty(ref _RoundCouponWallThickness, value);
        }

        private double _CouponPlateThickness = 2.0;                 // default
        public double CouponPlateThickness
        {
            get => _CouponPlateThickness;
            set => SetProperty(ref _CouponPlateThickness, value);
        }

        private void MeasureCouponHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasureCoupon, null,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void MoveToOriginHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.MoveToOrigin, null,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void DryRunHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.DryRun, new IntArgs() { I = 1 },
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        public double[] PartHeightDiff { get; set; } = new double[4];
        private void HeightDiffHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            PartHeightDiff[Args.I] = Args.D;
            NotifyPropertyChanged(nameof(PartHeightDiff));
        }

        public double _FinalPartHeight = 0;
        public double FinalPartHeight
        {
            get => _FinalPartHeight;
            set
            {
                SetProperty(ref _FinalPartHeight, value);
                NotifyPropertyChanged(nameof(PrintheadHeight));
            }
        }

        private void FinalPartHeightHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            FinalPartHeight = Args.D;
        }

        public double _ActualPartHeight = 0;
        public double ActualPartHeight
        {
            get => _ActualPartHeight;
            set { SetProperty(ref _ActualPartHeight, value); }
        }

        private void ActualPartHeightHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            ActualPartHeight = Args.D;
        }

        public double _DesignPartHeight;
        public double DesignPartHeight
        {
            get => _DesignPartHeight;
            set { SetProperty(ref _DesignPartHeight, value); }
        }

        private void DesignPartHeightHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            DesignPartHeight = Args.D;
        }

        public double _WorkingDistance;
        public double WorkingDistance
        {
            get => _WorkingDistance;
            set
            {
                if (_WorkingDistance != value)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.WorkingDistance, new DoubleArgs() { D = value }));
                }
            }
        }

        private void WorkingDistanceHandler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs Args)
        {
            if (sender != this)
            {
                _WorkingDistance = Args.D;
                NotifyPropertyChanged(nameof(WorkingDistance));
                NotifyPropertyChanged(nameof(PrintheadHeight));
            }
        }

        public double PrintheadHeight => FinalPartHeight + WorkingDistance;

        #endregion Setup Tab

        #region Movement Control

        private bool _EnableMovement = true;                        // Set to false when user requests motion, set to true when motion completed (whether or not successful)
        public bool EnableMovement
        {
            get => _EnableMovement && !SystemUnsafe && !IsAborted;  // Don't allow motion until user presses recover button
            set => SetProperty(ref _EnableMovement, value);
        }

        private bool _XYSelected = true;
        public bool XYSelected
        {
            get => _XYSelected;
            set => SetProperty(ref _XYSelected, value);
        }

        public bool SavedXYSelected;
        private int _MaintenanceOptionIdx;
        public int MaintenanceOptionIdx
        {
            get => _MaintenanceOptionIdx;
            set
            {
                if (value != _MaintenanceOptionIdx)
                {
                    if (value == 1)                                 // Entering Independent Z movement tab
                    {
                        SavedXYSelected = XYSelected;
                        XYSelected = false;
                    }
                    else if (_MaintenanceOptionIdx == 1)            // Leaving Independent Z movement tab
                        XYSelected = SavedXYSelected;

                    SetProperty(ref _MaintenanceOptionIdx, value);
                }
            }
        }

        public ICommand SelectXYToggle { get; set; }
        public ICommand JogXPlus { get; set; }
        public ICommand JogXMinus { get; set; }
        public ICommand JogYPlus { get; set; }
        public ICommand JogYMinus { get; set; }
        public ICommand JogZUp { get; set; }
        public ICommand JogZDown { get; set; }
        public ICommand HomeAll { get; set; }
        public ICommand HomeX { get; set; }
        public ICommand HomeY { get; set; }
        public ICommand HomeZ { get; set; }
        public ICommand Extrude { get; set; }
        public ICommand Retract { get; set; }

        public ICommand JogZ1Down { get; set; }
        public ICommand JogZ1Up { get; set; }
        public ICommand JogZ2Down { get; set; }
        public ICommand JogZ2Up { get; set; }
        public ICommand JogZ3Down { get; set; }
        public ICommand JogZ3Up { get; set; }
        public ICommand HomeZ1 { get; set; }
        public ICommand HomeZ2 { get; set; }
        public ICommand HomeZ3 { get; set; }
        public ICommand MoveToPoint { get; set; }
        public ICommand TransferCoordsToAbsolute { get; set; }

        private void InitMovementControl()
        {
            SelectXYToggle = new DelegateCommand(SelectXYToggleHandler, (object o) => EnableMovement);
            JogXPlus = new DelegateCommand(JogXPlusHandler, (object o) => EnableMovement);
            JogXMinus = new DelegateCommand(JogXMinusHandler, (object o) => EnableMovement);
            JogYPlus = new DelegateCommand(JogYPlusHandler, (object o) => EnableMovement);
            JogYMinus = new DelegateCommand(JogYMinusHandler, (object o) => EnableMovement);
            JogZUp = new DelegateCommand(JogZUpHandler, (object o) => EnableMovement);
            JogZDown = new DelegateCommand(JogZDownHandler, (object o) => EnableMovement);
            HomeAll = new DelegateCommand(HomeAllHandler, (object o) => EnableMovement);
            HomeX = new DelegateCommand(HomeXHandler, (object o) => EnableMovement);
            HomeY = new DelegateCommand(HomeYHandler, (object o) => EnableMovement);
            HomeZ = new DelegateCommand(HomeZHandler, (object o) => EnableMovement);
            Extrude = new DelegateCommand(ExtrudeHandler, (object o) => EnableMovement);
            Retract = new DelegateCommand(RetractHandler, (object o) => EnableMovement);
            JogZ1Down = new DelegateCommand(JogZ1DownHandler, (object o) => EnableMovement);
            JogZ1Up = new DelegateCommand(JogZ1UpHandler, (object o) => EnableMovement);
            JogZ2Down = new DelegateCommand(JogZ2DownHandler, (object o) => EnableMovement);
            JogZ2Up = new DelegateCommand(JogZ2UpHandler, (object o) => EnableMovement);
            JogZ3Down = new DelegateCommand(JogZ3DownHandler, (object o) => EnableMovement);
            JogZ3Up = new DelegateCommand(JogZ3UpHandler, (object o) => EnableMovement);
            HomeZ1 = new DelegateCommand(HomeZ1Handler, (object o) => EnableMovement);
            HomeZ2 = new DelegateCommand(HomeZ2Handler, (object o) => EnableMovement);
            HomeZ3 = new DelegateCommand(HomeZ3Handler, (object o) => EnableMovement);
            MoveToPoint = new DelegateCommand(MoveToPointHandler, (object o) => EnableMovement);
            TransferCoordsToAbsolute = new DelegateCommand(TransferCoordsToAbsoluteHandler, (object o) => EnableMovement);
        }

        #region Jogging XY

        private void SelectXYToggleHandler(object obj)
        {
            XYSelected = !XYSelected;
        }

        public double[] JogDistanceSource { get; set; } = { 0.1, 1, 5, 10, 25, 50, 100 };

        private double _JogDistance = 1;
        public double JogDistance
        {
            get => _JogDistance;
            set => SetProperty(ref _JogDistance, value);
        }

        private void JogXPlusHandler(object obj)
        {
            if (XYSelected)
            {
                var Args = new MovementArgs(AxisID.X, JogDistance, DefaultXYSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                               new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        private void JogXMinusHandler(object obj)
        {
            if (XYSelected)
            {
                EnableMovement = false;
                var Args = new MovementArgs(AxisID.X, -JogDistance, DefaultXYSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                              new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                              new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        private void JogYPlusHandler(object obj)
        {
            if (XYSelected)
            {
                EnableMovement = false;
                var Args = new MovementArgs(AxisID.Y, JogDistance, DefaultXYSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                               new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        private void JogYMinusHandler(object obj)
        {
            if (XYSelected)
            {
                EnableMovement = false;
                var Args = new MovementArgs(AxisID.Y, -JogDistance, DefaultXYSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                               new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        double DefaultXYSpeed => UseNormalSpeed ? NormalXYSpeed : SlowXYSpeed;

        private bool _UseNormalSpeed = false;
        public bool UseNormalSpeed
        {
            get => _UseNormalSpeed;
            set => SetProperty(ref _UseNormalSpeed, value);
        }

        private double _NormalXYSpeed;
        public double NormalXYSpeed
        {
            get => _NormalXYSpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.NormalXYSpeed, new DoubleArgs() { D = value }));
        }

        private void NormalXYSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _NormalXYSpeed = Args.D;
            NotifyPropertyChanged(nameof(NormalXYSpeed));
        }

        private double _SlowXYSpeed;
        public double SlowXYSpeed
        {
            get => _SlowXYSpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SlowXYSpeed, new DoubleArgs() { D = value }));
        }

        private void SlowXYSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _SlowXYSpeed = Args.D;
            NotifyPropertyChanged(nameof(SlowXYSpeed));
        }

        #endregion Jogging XY

        #region Jogging Z

        private void JogZUpHandler(object obj)
        {
            if (!XYSelected)
            {
                EnableMovement = false;
                var Args = new MovementArgs(AxisID.Z, -JogDistance, DefaultZSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                               new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        private void JogZDownHandler(object obj)
        {
            if (!XYSelected)
            {
                EnableMovement = false;
                var Args = new MovementArgs(AxisID.Z, JogDistance, DefaultZSpeed);
                CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                               new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
            }
        }

        private void JogZ1UpHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z1, -JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void JogZ1DownHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z1, JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void JogZ2UpHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z2, -JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void JogZ2DownHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z2, JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void JogZ3UpHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z3, -JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void JogZ3DownHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.Z3, JogDistance, DefaultZSpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.MoveRelativeInd, Args,
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        double DefaultZSpeed => UseNormalSpeed ? NormalZSpeed : SlowZSpeed;

        private double _NormalZSpeed;
        public double NormalZSpeed
        {
            get => _NormalZSpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.NormalZSpeed, new DoubleArgs() { D = value }));
        }

        private void NormalZSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _NormalZSpeed = Args.D;
            NotifyPropertyChanged(nameof(NormalZSpeed));
        }

        private double _SlowZSpeed;
        public double SlowZSpeed
        {
            get => _SlowZSpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SlowZSpeed, new DoubleArgs() { D = value }));
        }

        private void SlowZSpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _SlowZSpeed = Args.D;
            NotifyPropertyChanged(nameof(SlowZSpeed));
        }

        #endregion Jogging Z

        #region Homing

        private void HomeAllHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = -1 },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeXHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.X) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeYHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.Y) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeZHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.Z) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeZ1Handler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.Z1) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeZ2Handler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.Z2) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void HomeZ3Handler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.Home, new IntArgs() { I = (1 << (int)AxisID.Z3) },
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        #endregion Homing

        #region Extruder Jogging

        private string _JogEDistanceStr;
        public string JogEDistanceStr
        {
            get => _JogEDistanceStr;
            set
            {
                SetProperty(ref _JogEDistanceStr, value.ToString());
                if (Double.TryParse(_JogEDistanceStr, out double tmp))
                {
                    JogEDistance = tmp;
                }
            }
        }

        public double[] JogEDistanceSource { get; set; } = { 0.1, 1, 5 };

        private double _JogEDistance = 1;
        public double JogEDistance
        {
            get => _JogEDistance;
            set => SetProperty(ref _JogEDistance, value);
        }

        private void ExtrudeHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.E, JogEDistance, DefaultESpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                          new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
        }

        private void RetractHandler(object obj)
        {
            EnableMovement = false;
            var Args = new MovementArgs(AxisID.E, -JogEDistance, DefaultESpeed);
            CommonEvents.Processor.AddTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMoveRelative, Args,
                                          new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, Args,
                                          new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true))));
        }

        private bool _UseNormalESpeed = true;
        public bool UseNormalESpeed
        {
            get => _UseNormalESpeed;
            set => SetProperty(ref _UseNormalESpeed, value);
        }

        double DefaultESpeed => UseNormalESpeed ? NormalESpeed : SlowESpeed;

        private double _NormalESpeed;
        public double NormalESpeed
        {
            get => _NormalESpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.NormalESpeed, new DoubleArgs() { D = value }));
        }

        private void NormalESpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _NormalESpeed = Args.D;
            NotifyPropertyChanged(nameof(NormalESpeed));
        }

        private double _SlowESpeed;
        public double SlowESpeed
        {
            get => _SlowESpeed;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.SlowESpeed, new DoubleArgs() { D = value }));
        }

        private void SlowESpeedHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _SlowESpeed = Args.D;
            NotifyPropertyChanged(nameof(SlowESpeed));
        }

        #endregion Extruder Jogging

        #region Move Absolute

        private double _MovePositionX;
        public double MovePositionX
        {
            get => _MovePositionX;
            set => SetProperty(ref _MovePositionX, value);
        }

        private double _MovePositionY;
        public double MovePositionY
        {
            get => _MovePositionY;
            set => SetProperty(ref _MovePositionY, value);
        }

        private double _MovePositionZ;
        public double MovePositionZ
        {
            get => _MovePositionZ;
            set => SetProperty(ref _MovePositionZ, value);
        }

        private void MoveToPointHandler(object obj)
        {
            EnableMovement = false;
            var ArgsX = new MovementArgs() {  AxisID = AxisID.X, IsPartCoordinates = false, Position = MovePositionX, Speed = UseNormalSpeed ? NormalXYSpeed : SlowXYSpeed };
            var ArgsY = new MovementArgs() {  AxisID = AxisID.Y, IsPartCoordinates = false, Position = MovePositionY, Speed = UseNormalSpeed ? NormalXYSpeed : SlowXYSpeed };
            var ArgsZ = new MovementArgs() { AxisID = AxisID.Z, IsPartCoordinates = false, Position = MovePositionZ, Speed = UseNormalSpeed ? NormalZSpeed : SlowZSpeed };

            TaskEventBase Task = new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsX,
                                 new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsY,
                                 new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsX,
                                 new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsY))));
;
            if (MovePositionZ < Axes[2].Position)                   // Moving table up (potential collision), so move x,y first, then z
            {
                Task.AddAsLastTask(new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsZ,
                                   new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsZ)));
            }
            else                                                    // Moving table down, move z first, then x,y
            {
                Task = new TaskEvent<MovementArgs>(this, CommonEvents.StartMove, ArgsZ,
                       new TaskEvent<MovementArgs>(this, CommonEvents.WaitForMove, ArgsZ, 
                       Task));
            }

            Task.AddAsLastTask(new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true));
            CommonEvents.Processor.AddTask(Task);
        }

        private void TransferCoordsToAbsoluteHandler(object obj)
        {
            MovePositionX = Axes[0].Position;
            MovePositionY = Axes[1].Position;
            MovePositionZ = Axes[2].Position;
        }

        #endregion Move Absolute

        #endregion Movement Control

        #region Printer Tab

        private Visibility _ShowPrintProgress = Visibility.Collapsed;
        public Visibility ShowPrintProgress
        {
            get => _ShowPrintProgress;
            set => SetProperty(ref _ShowPrintProgress, value);
        }

        private Visibility _ShowPause = Visibility.Collapsed;
        public Visibility ShowPause
        {
            get => _ShowPause;
            set => SetProperty(ref _ShowPause, value);
        }

        private Visibility _ShowCancelAndResume = Visibility.Collapsed;
        public Visibility ShowCancelAndResume
        {
            get => _ShowCancelAndResume;
            set => SetProperty(ref _ShowCancelAndResume, value);
        }
        private Visibility _ShowPauseSecction = Visibility.Collapsed;
        public Visibility ShowPauseSecction
        {
            get => _ShowPauseSecction;
            set => SetProperty(ref _ShowPauseSecction, value);
        }

        private Visibility _ShowPrintingTime = Visibility.Visible;
        public Visibility ShowPrintingTime
        {
            get => _ShowPrintingTime;
            set => SetProperty(ref _ShowPrintingTime, value);
        }

        private Visibility _ShowFileProgress = Visibility.Visible;
        public Visibility ShowFileProgress
        {
            get => _ShowFileProgress;
            set => SetProperty(ref _ShowFileProgress, value);
        }


        private bool _BeginPrintEnabled;
        public bool BeginPrintEnabled
        {
            get => _BeginPrintEnabled;
            set => SetProperty(ref _BeginPrintEnabled, value);
        }

        public DateTime StartPrintTime { get; set; }

        private TimeSpan _ElapsedTime;
        public TimeSpan ElapsedPrintTime
        {
            get => _ElapsedTime;
            set => SetProperty(ref _ElapsedTime, value);
        }

        private Timer ElapsedTimeTimer;
        private void PrintHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            StartPrintTime = DateTime.Now;
            NotifyPropertyChanged(nameof(StartPrintTime));
            ElapsedPrintTime = DateTime.Now - StartPrintTime;

            ElapsedTimeTimer = new Timer(ElapsedTimeHandler, null, 0, 1000);
        }

        private void ElapsedTimeHandler(object? obj)
        {
            ElapsedPrintTime = DateTime.Now - StartPrintTime;
        }

        private int _CurrentLayer;
        public int CurrentLayer
        {
            get => _CurrentLayer;
            set => SetProperty(ref _CurrentLayer, value);
        }

        private int _Percentage;
        public int Percentage
        {
            get => _Percentage;
            set => SetProperty(ref _Percentage, value);
        }

        private void CurrentLayerHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs args)
        {
            CurrentLayer = args.I;
            Percentage = (int) Math.Round((100.0 * CurrentLayer) / TotalLayers);
        }

        private int _TotalLayers;
        public int TotalLayers
        {
            get => _TotalLayers;
            set => SetProperty(ref _TotalLayers, value);
        }

        private string _SelectedFile;
        public string SelectedFile
        {
            get => _SelectedFile;
            set => SetProperty(ref _SelectedFile, value);
        }

        public void SelectFileResponseHandler(IDescribe Sender, GatedEventBase ThisEvent, Int2String2Args Args)
        {
            if (Args.S != "")
            {
                SelectedFile = Args.S;
                TotalLayers = Args.I;
            }
        }

        #endregion Printer Tab

        #region Maintenance Tab

        private double _LevelHeight1;
        public double LevelHeight1
        {
            get => _LevelHeight1;
            set => SetProperty(ref _LevelHeight1, value);
        }

        private void LevelHeight1Handler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            LevelHeight1 = args.D;
        }

        private double _LevelHeight2;
        public double LevelHeight2
        {
            get => _LevelHeight2;
            set => SetProperty(ref _LevelHeight2, value);
        }

        private void LevelHeight2Handler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            LevelHeight2 = args.D;
        }

        private double _LevelHeight3;
        public double LevelHeight3
        {
            get => _LevelHeight3;
            set => SetProperty(ref _LevelHeight3, value);
        }

        private void LevelHeight3Handler(IDescribe sender, GatedEventBase thisEvent, DoubleArgs args)
        {
            LevelHeight3 = args.D;
        }

        public ICommand TestFire { get; set; }
        public ICommand LevelBed { get; set; }

        private void InitMaintenanceTab()
        {
            TestFire = new DelegateCommand(TestFireHandler, (object o) => EnableMovement);
            LevelBed = new DelegateCommand(LevelBedHandler, (object o) => EnableMovement);
        }

        private int _MaxLaserPower;
        public int MaxLaserPower
        {
            get => _MaxLaserPower;
            set => SetProperty(ref _MaxLaserPower, value);
        }

        private void MaxLaserPowerHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs args)
        {
            MaxLaserPower = args.I;
        }

        private void TestFireHandler(object obj)
        {
            EnableMovement = false;
            CommonEvents.Processor.AddTask(new TaskEvent<IntIntArgs>(this, AppEvents.LaserTestFire, new IntIntArgs() { I = LaserWatts, I2 = LaserDuration }, 
                                           new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
        }

        private void LevelBedHandler(object obj)
        {
            EnableMovement = false;
            MessageBoxResult result = MessageBox.Show("Is the bed clear of obstructions?", "Auto Bed Leveling", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.None);
            if (result == MessageBoxResult.Yes)
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AppEvents.LevelBed, null,
                                               new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(MovementTaskComplete), null, true)));
            }
            else
                EnableMovement = true;
        }

        private bool _LaserEnabled = false;
        public bool LaserEnabled
        {
            get => _LaserEnabled;
            set
            {
                if (value != _LaserEnabled)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(value)));
                }
            }
        }

        private void LaserEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _LaserEnabled = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(LaserEnabled));
                    if (!LaserEnabled)
                    {
                        LaserWatts = 0;
                    }
                });
            }
        }

        private bool _LaserAimingOn = false;
        public bool LaserAimingOn
        {
            get => _LaserAimingOn;
            set
            {
                if (value != _LaserAimingOn)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserAimingOn, new DigitalStateArgs(value)));
                }
            }
        }

        private void LaserAimingHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _LaserAimingOn = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(LaserAimingOn));
                });
            }
        }

        private int _LaserWatts = 0;
        public int LaserWatts 
        { 
            get => _LaserWatts;
            set =>  SetProperty(ref _LaserWatts, value); 
        }

        private int _LaserDuration = 0;
        public int LaserDuration 
        { 
            get => _LaserDuration;
            set =>  SetProperty(ref _LaserDuration, value); 
        }

        private double _PowerCalSlope;
        public double PowerCalSlope
        {
            get => _PowerCalSlope;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PowerCalSlope, new DoubleArgs() { D = value }));
        }

        private void PowerCalSlopeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _PowerCalSlope = Args.D;
            NotifyPropertyChanged(nameof(PowerCalSlope));
        }

        private double _PowerCalYIntercept;
        public double PowerCalYIntercept
        {
            get => _PowerCalYIntercept;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PowerCalYIntercept, new DoubleArgs() { D = value }));
        }

        private void PowerCalYInterceptHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _PowerCalYIntercept = Args.D;
            NotifyPropertyChanged(nameof(PowerCalYIntercept));
        }

        private double _PartHeightSensorXOffset;
        public double PartHeightSensorXOffset
        {
            get => _PartHeightSensorXOffset;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorXOffset, new DoubleArgs() { D = value }));
        }

        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _PartHeightSensorXOffset = Args.D;
            NotifyPropertyChanged(nameof(PartHeightSensorXOffset));
        }

        private double _PartHeightSensorYOffset;
        public double PartHeightSensorYOffset
        {
            get => _PartHeightSensorYOffset;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorYOffset, new DoubleArgs() { D = value }));
        }

        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _PartHeightSensorYOffset = Args.D;
            NotifyPropertyChanged(nameof(PartHeightSensorYOffset));
        }

        private double _PartHeightSensorZOffset;
        public double PartHeightSensorZOffset
        {
            get => _PartHeightSensorZOffset;
            set => CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.PartHeightSensorZOffset, new DoubleArgs() { D = value }));
        }

        private void PartHeightSensorZOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _PartHeightSensorZOffset = Args.D;
            NotifyPropertyChanged(nameof(PartHeightSensorZOffset));
        }

        #endregion Maintenance Tab

        #region Status Popup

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

        private void HomingStatHandler(IDescribe Sender, GatedEventBase Event, Int2String2Args args)
        {
            if (args.I >= 0 && args.I < Axes.Length)
                Axes[args.I].HomingStat = (HomingStatType)args.I2;
        }

        private double _Z2OffsetFromHome;
        public double Z2OffsetFromHome
        {
            get => _Z2OffsetFromHome;
            set => SetProperty(ref _Z2OffsetFromHome, value);
        }

        private void Z2OffsetFromHomeHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Z2OffsetFromHome = args.D;
        }

        private double _Z3OffsetFromHome;
        public double Z3OffsetFromHome
        {
            get => _Z3OffsetFromHome;
            set => SetProperty(ref _Z3OffsetFromHome, value);
        }

        private void Z3OffsetFromHomeHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            Z3OffsetFromHome = args.D;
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

        public bool _IsAborted;
        public bool IsAborted
        {
            get => _IsAborted;
            set
            {
                SetProperty(ref _IsAborted, value);
                NotifyPropertyChanged(nameof(EnableMovement));
            }
        }

        private void IsAbortedHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs Args)
        {
            GUIDispatcher.Invoke(() =>
            {
                IsAborted = Args.B;
                if (IsAborted)
                {
                    ElapsedTimeTimer?.Dispose();
                }
            });
        }

        public bool EStopPressed { get; set; } = false;
        private void EStopPressedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            EStopPressed = Args.B;
            NotifyPropertyChanged(nameof(EStopPressed));
            NotifyPropertyChanged(nameof(SystemUnsafe));
        }

        public bool WireInContact { get; set; } = false;
        private void WireInContactHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            WireInContact = Args.B;
            NotifyPropertyChanged(nameof(WireInContact));
        }

        public bool LaserWarning { get; set; } = false;
        private void LaserWarningHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LaserWarning = Args.B;
            NotifyPropertyChanged(nameof(LaserWarning));
        }

        public bool LaserError { get; set; } = false;
        private void LaserErrorHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LaserError = Args.B;
            NotifyPropertyChanged(nameof(LaserError));
        }

        public bool LaserStatus { get; set; } = false;
        private void LaserStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LaserStatus = Args.B;
            NotifyPropertyChanged(nameof(LaserStatus));
        }
        
        public bool InnerAnteDoorOpen { get; set; } = false;
        private void InnerAnteDoorOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            InnerAnteDoorOpen = Args.B;
            NotifyPropertyChanged(nameof(InnerAnteDoorOpen));
        }

        public bool OuterAnteDoorOpen { get; set; } = false;
        private void OuterAnteDoorOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            OuterAnteDoorOpen = Args.B;
            NotifyPropertyChanged(nameof(OuterAnteDoorOpen));
        }

        public bool GlovePortOpen { get; set; } = false;
        private void GlovePortOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            GlovePortOpen = Args.B;
            NotifyPropertyChanged(nameof(GlovePortOpen));
        }

        public bool MainDoorOpen { get; set; } = false;
        private void MainDoorOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            MainDoorOpen = Args.B;
            NotifyPropertyChanged(nameof(MainDoorOpen));
        }

        private bool _SystemUnsafe = false;
        public bool SystemUnsafe
        {
            get => _SystemUnsafe || EStopPressed;
            set
            {
                _SystemUnsafe = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(EnableMovement));
            }
        }

        private void SystemUnsafeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            SystemUnsafe = Args.B;
        }

        public bool _ArgonValveOpen = false;
        public bool ArgonValveOpen
        {
            get => _ArgonValveOpen;
            set
            {
                if (ArgonValveOpen != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(value)));
            }
        }

        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _ArgonValveOpen = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(ArgonValveOpen));
                });
            }
        }

        public bool _DataLoggingOn = false;
        public bool DataLoggingOn
        {
            get => _DataLoggingOn;
            set
            {
                if (DataLoggingOn != value)
                {
                    TaskEventBase task = new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs(value));
                    if (value)                                      // Turning on logging, must send logging file name
                    {
                        var DataLoggingFilename = Path.Combine(FilePaths.MISC_VIDEO_FOLDER, $"DataLogging_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}.csv");
                        task = new TaskEvent<StringArgs>(this, CommonEvents.FileBeingPrinted, new StringArgs() { S = DataLoggingFilename }, task);
                    }

                    CommonEvents.Processor.AddTask(task);
                }
            }
        }

        private void EnableDataLoggingHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            GUIDispatcher.Invoke(() =>                              // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
            {
                _DataLoggingOn = Args.B;
                NotifyPropertyChanged(nameof(DataLoggingOn));
            });
        }

        public bool _GasSamplingOn = false;
        public bool GasSamplingOn
        {
            get => _GasSamplingOn;
            set
            {
                if (GasSamplingOn != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.GasSamplingOn, new DigitalStateArgs(value)));
            }
        }
       
        private void GasSamplingOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _GasSamplingOn = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(GasSamplingOn));
                });
            }
        }

        public bool _InnerAnteDoorLockRelease = false;
        public bool InnerAnteDoorLockRelease
        {
            get => _InnerAnteDoorLockRelease;
            set
            {
                if (InnerAnteDoorLockRelease != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.InnerAnteDoorLockRelease, new DigitalStateArgs(value)));
            }
        }
       
        private void InnerAnteDoorLockReleaseHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _InnerAnteDoorLockRelease = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(InnerAnteDoorLockRelease));
                });
            }
        }

        public bool _OuterAnteDoorLockRelease = false;
        public bool OuterAnteDoorLockRelease
        {
            get => _OuterAnteDoorLockRelease;
            set
            {
                if (OuterAnteDoorLockRelease != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.OuterAnteDoorLockRelease, new DigitalStateArgs(value)));
            }
        }
       
        private void OuterAnteDoorLockReleaseHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _OuterAnteDoorLockRelease = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(OuterAnteDoorLockRelease));
                });
            }
        }

        public bool _MainDoorLockRelease = false;
        public bool MainDoorLockRelease
        {
            get => _MainDoorLockRelease;
            set
            {
                if (MainDoorLockRelease != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.MainDoorLockRelease, new DigitalStateArgs(value)));
            }
        }
       
        private void MainDoorLockReleaseHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
            {
                GUIDispatcher.Invoke(() =>                          // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
                {
                    _MainDoorLockRelease = Args.State == eDigitalState.True;
                    NotifyPropertyChanged(nameof(MainDoorLockRelease));
                });
            }
        }

        #endregion Status Popup

        #region About Tab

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
        #endregion About Tab

        private void MovementTaskComplete(object obj)
        {
            EnableMovement = true;
        }

        #region IDescribe

        public string Describe() { return "MainViewModel"; }

        #endregion

        public void Dispose()
        {

        }
    }
}
