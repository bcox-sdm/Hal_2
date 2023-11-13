using Essentium3D.DesktopApps.Domain;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.SmartFeeder.HMI.Models;
using Essentium3D.SmartFeeder.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows;
using System.Net.NetworkInformation;
using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.SmartFeeder.HMI.ViewModel
{
    /// <summary>
    /// Smart Feeder View Model
    /// </summary>
    public class MainWindowVM : ViewModelBase, IDisposable, IDescribe
    {
        #region Description
        /*
		 *	Description:
		 *		[None]
		 *	
		 *	Application:
		 *		[None]
		 *		
		 *	Developer:
		 *		[None]
		 *		
		 */
        #endregion Description

        #region Members
        private DispatcherTimer _dispatcherTimer;
        private InitEventProcessor initEventProcessor;

        #endregion Members

        #region Properties

        private bool _ConnectionStatus;

        public bool ConnectionStatus
        {
            get => _ConnectionStatus;
            set => SetProperty(ref _ConnectionStatus, value);
        }


        private int _SelectedToolhead = 0;

        public int SelectedToolhead
        {
            get => _SelectedToolhead;
            set => SetProperty(ref _SelectedToolhead, value);
        }

        private int _ExtruderPositionT0 =0;

        public int ExtruderPositionT0
        {
            get => _ExtruderPositionT0;
            set => SetProperty(ref _ExtruderPositionT0, value);
        }


        private int _ExtruderPositionT1 = 0;

        public int ExtruderPositionT1
        {
            get => _ExtruderPositionT1;
            set => SetProperty(ref _ExtruderPositionT1, value);
        }


        private int _DistanceSteps;
        public int DistanceSteps
        {
            get => _DistanceSteps;
            set => SetProperty(ref _DistanceSteps, value);
        }
        private int _JogSpeed;
        public int JogSpeed
        {
            get => _JogSpeed;
            set => SetProperty(ref _JogSpeed, value);
        }

        private string _Version;
        public string Version
        {
            get => _Version;
            set => SetProperty(ref _Version, value);
        }

        private ISmartFeeder _SmartFeeder;
        public ISmartFeeder SmartFeeder
        {
            get => _SmartFeeder;
            set => SetProperty(ref _SmartFeeder, value);
        }

        private bool[] _canisterArray = new bool[] { true, false, false, false };
        public bool[] CanisterArray
        {
            get { return _canisterArray; }
        }

        private Canisters _SelectedCanister;
        public Canisters SelectedCanister
        {
            get => _SelectedCanister;
            set => SetProperty(ref _SelectedCanister, value);
        }

        private ObservableCollection<CanisterStatus> _canisterStatuses = new ObservableCollection<CanisterStatus>();

        public ObservableCollection<CanisterStatus> CanisterStatuses
        {
            get => _canisterStatuses;
            set => SetProperty(ref _canisterStatuses, value);
        }

        #endregion Properties

        #region Commands
        private ICommand _Connect;
        public ICommand Connect
        {
            get { return _Connect ?? (_Connect = new DelegateCommand(p => SmartFeeder.Connect(), o => true)); }
        }

        private ICommand _Disconnect;
        public ICommand Disconnect
        {
            get { return _Disconnect ?? (_Disconnect = new DelegateCommand(p => SmartFeeder.Disconnect(), o => true)); }
        }


        private ICommand _Initialize;
        public ICommand Initialize
        {
            get { return _Initialize ?? (_Initialize = new DelegateCommand(p => SmartFeeder.InitializeCanisters(), o => true)); }
        }


        private ICommand _Load;
        public ICommand Load
        {
            get { return _Load ?? (_Load = new DelegateCommand(p =>
            {
                SmartFeeder.CanHandleTorqueError = true;
                SmartFeeder.Load((int)SelectedCanister, JogSpeed);
            }
            , o => true)); }
        }

        private ICommand _Unload;
        public ICommand UnLoad
        {
            get { return _Unload ?? (_Unload = new DelegateCommand(p =>
            {
                SmartFeeder.CanHandleTorqueError = true;
                SmartFeeder.Unload((int)SelectedCanister, JogSpeed);
            }
            , o => true)); }
        }


        private ICommand _Stop;
        public ICommand Stop
        {
            get { return _Stop ?? (_Stop = new DelegateCommand(p => SmartFeeder.Stop((int)SelectedCanister), o => true)); }
        }

        private ICommand _StartAuto;
        public ICommand StartAuto
        {
            get { return _StartAuto ?? (_StartAuto = new DelegateCommand(p => SmartFeeder.StartAutoFeed((int)SelectedCanister), o => true)); }
        }

        private ICommand _StopAuto;
        public ICommand StopAuto
        {
            get { return _StopAuto ?? (_StopAuto = new DelegateCommand(p => SmartFeeder.StopAutoFeed((int)SelectedCanister), o => true)); }
        }


        private ICommand _GetVersion;
        public ICommand GetVersion
        {
            get { return _GetVersion ?? (_GetVersion = new DelegateCommand(p => SmartFeeder.GetVersion(), o => true)); }
        }

        private ICommand _EnableDebug;
        public ICommand EnableDebug
        {
            get { return _EnableDebug ?? (_EnableDebug = new DelegateCommand(p => SmartFeeder.EnableDebug(), o => true)); }
        }

        private ICommand _GetPreload;
        public ICommand GetPreload
        {
            get { return _GetPreload ?? (_GetPreload = new DelegateCommand(p => SmartFeeder.GetPreloadSensor((int)SelectedCanister), o => true)); }
        }

        private ICommand _JogUp;
        public ICommand JogUp
        {
            get { return _JogUp ?? (_JogUp = new DelegateCommand(p => SmartFeeder.Jog((int)SelectedCanister, JogSpeed), o => true)); }
        }

        private ICommand _JogDown;
        public ICommand JogDown
        {
            get { return _JogDown ?? (_JogDown = new DelegateCommand(p => SmartFeeder.Jog((int)SelectedCanister, -JogSpeed), o => true)); }
        }

        private ICommand _AutoUp;
        public ICommand AutoUp
        {
            get { return _AutoUp ?? (_AutoUp = new DelegateCommand(p => SendEventTest(Math.Abs(DistanceSteps)), o => true)); }
        }

        public void SendEventTest(int move)
        {
            int updatePosition = 0;
            switch (SelectedToolhead)
            {
                case 0:
                    ExtruderPositionT0 += move;
                    updatePosition = ExtruderPositionT0;
                    break;
                case 1:
                    ExtruderPositionT1 += move;
                    updatePosition = ExtruderPositionT1;
                    break;
            }

            CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, CommonEvents.ExtruderPosition, new IntDoubleArgs() { I = SelectedToolhead, D = updatePosition }));
        }

        private ICommand _AutoDown;
        public ICommand AutoDown
        {
            get { return _AutoDown ?? (_AutoDown = new DelegateCommand(p => SendEventTest(-Math.Abs(DistanceSteps)), o => true)); }
        }



        private ICommand _GetHeadSwitch;
        public ICommand GetHeadSwitch
        {
            get { return _GetHeadSwitch ?? (_GetHeadSwitch = new DelegateCommand(p => SmartFeeder.GetHeadSwitch((int)SelectedCanister), o => true)); }
        }


        private ICommand _MoveRelative;
        public ICommand MoveRelative
        {
            get { return _MoveRelative ?? (_MoveRelative = new DelegateCommand(p => SmartFeeder.MoveSteps((int)SelectedCanister, DistanceSteps, JogSpeed), o => true)); }
        }

        private ICommand _ResetMotor;

        public ICommand ResetMotor
        {
            get { return _ResetMotor ?? (_ResetMotor = new DelegateCommand(p => SmartFeeder.ResetMotor((int)SelectedCanister), o => true)); }
        }

        #endregion Commands

        #region Constructor
        public MainWindowVM()
        {
            var EventContainers = new List<System.Type>() { typeof(CommonEvents) };
            initEventProcessor = new InitEventProcessor("Smart Feeder", EventContainers);

            initEventProcessor.DoSoftInit();

            Ping myPing = new Ping();
            PingReply reply = myPing.Send(Properties.Settings.Default.IPAddress,Properties.Settings.Default.Port);
            if (reply != null && reply.Status == IPStatus.Success)
            {

                using (SmartFeeder = new ClearCoreSmartFeeder(Properties.Settings.Default.IPAddress,
                                                       Properties.Settings.Default.Port,
                                                       Properties.Settings.Default.NumberOfCanisters,
                                                       Properties.Settings.Default.IgnoreHeadSwitch))
                { 
                }
            }
            else
            {
                var result = MessageBox.Show("Feeder not found, Do you want to work with simulator?", "Feeder not connected", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    using (SmartFeeder = new ClearCoreSmartFeeder(Properties.Settings.Default.localhost,
                                                            Properties.Settings.Default.Port,
                                                            Properties.Settings.Default.NumberOfCanisters,
                                                            Properties.Settings.Default.IgnoreHeadSwitch))
                    { }
                }
                else
                    throw new Exception("Not possible to run without connection");
            }

            this.Version = SmartFeeder.FirmwareVersion.ToString();
            
            _dispatcherTimer = new DispatcherTimer { Interval = new TimeSpan(0, 0, 0, 0, 300) };
            _dispatcherTimer.Tick += DispatcherTimer_Tick;
            _dispatcherTimer.Start();

            JogSpeed = 1250;
            DistanceSteps = 50;

            //SmartFeeder.TorqueErrorDetected += SmartFeeder_TorqueErrorDetected;
            GatedEventBase.Subscribe(CommonEvents.HseEvent, HseEventHandler);

        }

        private void HseEventHandler(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            switch (args.Severity)
            {
                case ErrorSeverity.Information:
                case ErrorSeverity.NonCritical:
                    var modelName = args.Model;
                    switch (modelName)
                    {
                        case ModelNames.Canister0:
                        case ModelNames.Canister1:
                        case ModelNames.Canister2:
                        case ModelNames.Canister3:
                            var msg = args.Message;
                            MessageBox.Show($"Canister {args.Model}\n {msg}");
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }

        }
        /*
        private void SmartFeeder_TorqueErrorDetected(object? sender, int e)
        {
            MessageBox.Show($"Torque Error Detected on Canister {e}");
        }
        */

        private void UpdateCanisterStatuses()
        {
            CanisterStatuses = new ObservableCollection<CanisterStatus>();
            for (int i = 0; i < SmartFeeder.NumberOfCanisters; i++)
            {
                var canisterID = "Canister ";
                switch (i)
                {
                    case 0:
                        canisterID += "T0-A";
                        break;
                    case 1:
                        canisterID += "T0-B";
                        break;
                    case 2:
                        canisterID += "T1-A";
                        break;
                    case 3:
                        canisterID += "T1-B";
                        break;
                    default:
                        break;
                }
                CanisterStatuses.Add(new CanisterStatus()
                {
                    CanisterId = canisterID,
                    PreloadSensor = SmartFeeder.PreloadSensors[i],
                    State = SmartFeeder.GetState(i),
                    Torque = SmartFeeder.Torques[i],
                    Status = SmartFeeder.MotorStatus[i],
                    HeadSwitch = SmartFeeder.ToolheadSensors[(int)i / 2],
                    TorqueAverage = SmartFeeder.TorqueAverageList[i].Count > 0 ? Math.Round(SmartFeeder.TorqueAverageList[i].Average(),2) : double.NaN,
                    TorqueSetPoint = (SmartFeeder as ClearCoreSmartFeeder)?.TorqueSetPoint[i] ?? double.NaN
                }) ;

                ConnectionStatus = SmartFeeder.IsConnected;

                this.Version = SmartFeeder.FirmwareVersion.ToString();
            }
            
        }

        private void DispatcherTimer_Tick(object? sender, EventArgs e)
        {

            UpdateCanisterStatuses();
        }


        public void Dispose()
        {
            SmartFeeder.Disconnect();
            _dispatcherTimer.Stop();
        }

        public string Describe(string Preface = "")
        {
            return Preface + "Smart Feeder HMI";
        }

        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public



        #endregion Public

        #region Protected



        #endregion Protected

        #region Private



        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

}
