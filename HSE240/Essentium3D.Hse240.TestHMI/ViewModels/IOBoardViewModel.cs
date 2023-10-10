using Common.Events;
using Common;
using Common.GatedEvents;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Grpc.Net.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public class IOBoardViewModel : DeviceBase, IDescribe, INotifyPropertyChanged, IDisposable
    {
        private readonly AdvanceServiceClient _advanceServiceClient;
        private readonly MaintenanceServiceClient _maintenanceServiceClient;

        public IOBoardViewModel(GrpcChannel _channel)
        {
            _log = log4net.LogManager.GetLogger(Describe());

            GatedEventBase.Subscribe<BoolArgs>(gEventID.IOBoardConnected, IOBoardConnectedHandler);
            CommonEvents.BuildVolumeDoorOpen.Event += BuildVolumeDoorOpenHandler;
            GatedEventBase.Subscribe<IntBoolArgs>(gEventID.ToolHeadRelayOn, ToolHeadRelayOnHandler);
            CommonEvents.SafetyStatus.Event += SafetyStatusHandler;

            GatedEventBase.Subscribe<BoolArgs>(gEventID.InnerBedHeaterEnabled, InnerBedHeaterEnabledHandler);
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InnerBedHeaterSetpoint, InnerBedHeaterSetpointHandler);            // Deg C
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InnerBedHeaterTemperature, InnerBedHeaterTemperatureHandler);      // Deg C

            GatedEventBase.Subscribe<BoolArgs>(gEventID.OuterBedHeaterEnabled, OuterBedHeaterEnabledHandler);
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.OuterBedHeaterSetpoint, OuterBedHeaterSetpointHandler);            // Deg C
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.OuterBedHeaterTemperature, OuterBedHeaterTemperatureHandler);      // Deg C

            GatedEventBase.Subscribe<BoolArgs>(gEventID.InfraredHeater1Enabled, InfraredHeater1EnabledHandler);
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InfraredHeater1Setpoint, InfraredHeater1SetpointHandler);          // Deg C
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InfraredHeater1Temperature, InfraredHeater1TemperatureHandler);    // Deg C

            GatedEventBase.Subscribe<BoolArgs>(gEventID.InfraredHeater2Enabled, InfraredHeater2EnabledHandler);
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InfraredHeater2Setpoint, InfraredHeater2SetpointHandler);          // Deg C
            GatedEventBase.Subscribe<DoubleArgs>(gEventID.InfraredHeater2Temperature, InfraredHeater2TemperatureHandler);    // Deg C

            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.RedBuildVolumeLightOn, RedBuildVolumeLightOnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.GreenBuildVolumeLightOn, GreenBuildVolumeLightOnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.YellowBuildVolumeLightOn, YellowBuildVolumeLightOnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Alarm1LightOn, Alarm1LightOnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Alarm2LightOn, Alarm2LightOnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.SpareLightOn, SpareLightOnHandler);

            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Dryer1On, Dryer1OnHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Dryer2On, Dryer2OnHandler);

            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister0Closed, Canister0ClosedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister1Closed, Canister1ClosedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister2Closed, Canister2ClosedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister3Closed, Canister3ClosedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister4Closed, Canister4ClosedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Canister5Closed, Canister5ClosedHandler);

            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button1Pressed, Button1PressedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button2Pressed, Button2PressedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button3Pressed, Button3PressedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button4Pressed, Button4PressedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button5Pressed, Button5PressedHandler);
            GatedEventBase.Subscribe<DigitalStateArgs>(gEventID.Button6Pressed, Button6PressedHandler);

            _advanceServiceClient = new AdvanceServiceClient(_channel);
            _maintenanceServiceClient = new MaintenanceServiceClient(_channel);
            ConfigureTemperatureAdvancePanelCommands();
        }

        #region Miscellaneous

        public bool IOBoardConnected { get; set; } = false;
        private void IOBoardConnectedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IOBoardConnected = Args.B;
            NotifyPropertyChanged(nameof(IOBoardConnected));
        }

        eDigitalState _BuildVolumeDoorOpen = eDigitalState.Unknown;
        public eDigitalState BuildVolumeDoorOpen
        {
            get { return _BuildVolumeDoorOpen; }
            set
            {
                if (value != _BuildVolumeDoorOpen)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.BuildVolumeDoorOpen, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void BuildVolumeDoorOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _BuildVolumeDoorOpen = Args.State;
                NotifyPropertyChanged(nameof(BuildVolumeDoorOpen));
            }
        }

        //This is not IOBoard related but is a peripheral
        public bool HozzleSafety { get; set; } = false;
        private void ToolHeadRelayOnHandler(IDescribe Sender, GatedEventBase ThisEvent, IntBoolArgs Args)
        {
            if (Args.I == 0)
            {
                HozzleSafety = Args.B;
                NotifyPropertyChanged(nameof(HozzleSafety));
            }
            else
            {
                HozzleSafety1 = Args.B;
                NotifyPropertyChanged(nameof(HozzleSafety1));
            }
        }

        //This is not IOBoard related but is a peripheral
        public bool HozzleSafety1 { get; set; } = false;

        public string SafetyStatusStr { get; set; }
        public eSafetyStatus SafetyStatus { get; set; } = eSafetyStatus.Unknown;
        private void SafetyStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, SafetyStatusArgs Args)
        {
            SafetyStatus = Args.SafetyStatus;
            switch (SafetyStatus)
            {
                case eSafetyStatus.Normal:
                    SafetyStatusStr = "Normal";
                    break;
                case eSafetyStatus.OpenLid:
                    SafetyStatusStr = "Top Panel Open";
                    break;
                case eSafetyStatus.OpenThermalFuse:
                    SafetyStatusStr = "Thermal Fuse Open";
                    break;
                case eSafetyStatus.OpenThermostat:
                    SafetyStatusStr = "Thermostat Open";
                    break;
                case eSafetyStatus.OpenFrontDoor:
                    SafetyStatusStr = "Front Door Open";
                    break;
                case eSafetyStatus.OpenEStop:
                    SafetyStatusStr = "EStop Pressed";
                    break;
                default:
                    SafetyStatusStr = "Unknown";
                    break;
            }
            NotifyPropertyChanged(nameof(SafetyStatus));
            NotifyPropertyChanged(nameof(SafetyStatusStr));
        }

        public eDigitalState Dryer1On { get; set; } = eDigitalState.Unknown;
        private void Dryer1OnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Dryer1On = Args.State;
            NotifyPropertyChanged(nameof(Dryer1On));
        }

        public eDigitalState Dryer2On { get; set; } = eDigitalState.Unknown;
        private void Dryer2OnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Dryer2On = Args.State;
            NotifyPropertyChanged(nameof(Dryer2On));
        }

        #endregion Miscellaneous

        #region InnerBedHeater

        public bool InnerBedHeaterEnabled { get; set; } = false;
        private void InnerBedHeaterEnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            InnerBedHeaterEnabled = Args.B;
            NotifyPropertyChanged(nameof(InnerBedHeaterEnabled));
        }

        public double InnerBedHeaterSetpoint { get; set; }
        private void InnerBedHeaterSetpointHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InnerBedHeaterSetpoint = Args.D;
            NotifyPropertyChanged(nameof(InnerBedHeaterSetpoint));
        }

        public double InnerBedHeaterTemperature { get; set; }
        private void InnerBedHeaterTemperatureHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InnerBedHeaterTemperature = Args.D;
            NotifyPropertyChanged(nameof(InnerBedHeaterTemperature));
        }

        #endregion InnerBedHeater

        #region OuterBedHeater

        public bool OuterBedHeaterEnabled { get; set; } = false;
        private void OuterBedHeaterEnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            OuterBedHeaterEnabled = Args.B;
            NotifyPropertyChanged(nameof(OuterBedHeaterEnabled));
        }

        public double OuterBedHeaterSetpoint { get; set; }
        private void OuterBedHeaterSetpointHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            OuterBedHeaterSetpoint = Args.D;
            NotifyPropertyChanged(nameof(OuterBedHeaterSetpoint));
        }

        public double OuterBedHeaterTemperature { get; set; }
        private void OuterBedHeaterTemperatureHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            OuterBedHeaterTemperature = Args.D;
            NotifyPropertyChanged(nameof(OuterBedHeaterTemperature));
        }

        #endregion OuterBedHeater

        #region InfraredHeater1

        public bool InfraredHeater1Enabled { get; set; } = false;
        private void InfraredHeater1EnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            InfraredHeater1Enabled = Args.B;
            NotifyPropertyChanged(nameof(InfraredHeater1Enabled));
        }

        public double InfraredHeater1Setpoint { get; set; }
        private void InfraredHeater1SetpointHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InfraredHeater1Setpoint = Args.D;
            NotifyPropertyChanged(nameof(InfraredHeater1Setpoint));
        }

        public double InfraredHeater1Temperature { get; set; }
        private void InfraredHeater1TemperatureHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InfraredHeater1Temperature = Args.D;
            NotifyPropertyChanged(nameof(InfraredHeater1Temperature));
        }

        #endregion InfraredHeater1

        #region InfraredHeater2

        public bool InfraredHeater2Enabled { get; set; } = false;
        private void InfraredHeater2EnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            InfraredHeater2Enabled = Args.B;
            NotifyPropertyChanged(nameof(InfraredHeater2Enabled));
        }

        public double InfraredHeater2Setpoint { get; set; }
        private void InfraredHeater2SetpointHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InfraredHeater2Setpoint = Args.D;
            NotifyPropertyChanged(nameof(InfraredHeater2Setpoint));
        }

        public double InfraredHeater2Temperature { get; set; }
        private void InfraredHeater2TemperatureHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            InfraredHeater2Temperature = Args.D;
            NotifyPropertyChanged(nameof(InfraredHeater2Temperature));
        }

        #endregion InfraredHeater2

        #region Lights

        eDigitalState _RedBuildVolumeLightOn = eDigitalState.Unknown;
        public eDigitalState RedBuildVolumeLightOn
        {
            get { return _RedBuildVolumeLightOn; }
            set
            {
                if (value != _RedBuildVolumeLightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.RedBuildVolumeLightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void RedBuildVolumeLightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _RedBuildVolumeLightOn = Args.State;
                NotifyPropertyChanged(nameof(RedBuildVolumeLightOn));
            }
        }

        eDigitalState _GreenBuildVolumeLightOn = eDigitalState.Unknown;
        public eDigitalState GreenBuildVolumeLightOn
        {
            get { return _GreenBuildVolumeLightOn; }
            set
            {
                if (value != _GreenBuildVolumeLightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.GreenBuildVolumeLightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void GreenBuildVolumeLightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _GreenBuildVolumeLightOn = Args.State;
                NotifyPropertyChanged(nameof(GreenBuildVolumeLightOn));
            }
        }

        eDigitalState _YellowBuildVolumeLightOn = eDigitalState.Unknown;
        public eDigitalState YellowBuildVolumeLightOn
        {
            get { return _YellowBuildVolumeLightOn; }
            set
            {
                if (value != _YellowBuildVolumeLightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.YellowBuildVolumeLightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void YellowBuildVolumeLightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _YellowBuildVolumeLightOn = Args.State;
                NotifyPropertyChanged(nameof(YellowBuildVolumeLightOn));
            }
        }

        eDigitalState _Alarm1LightOn = eDigitalState.Unknown;
        public eDigitalState Alarm1LightOn
        {
            get { return _Alarm1LightOn; }
            set
            {
                if (value != _Alarm1LightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.Alarm1LightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void Alarm1LightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _Alarm1LightOn = Args.State;
                NotifyPropertyChanged(nameof(Alarm1LightOn));
            }
        }

        eDigitalState _Alarm2LightOn = eDigitalState.Unknown;
        public eDigitalState Alarm2LightOn
        {
            get { return _Alarm2LightOn; }
            set
            {
                if (value != _Alarm2LightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.Alarm2LightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void Alarm2LightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _Alarm2LightOn = Args.State;
                NotifyPropertyChanged(nameof(Alarm2LightOn));
            }
        }

        eDigitalState _SpareLightOn = eDigitalState.Unknown;
        public eDigitalState SpareLightOn
        {
            get { return _SpareLightOn; }
            set
            {
                if (value != _SpareLightOn)
                {
                    CommonEvents.Processor.AddTask(TaskEvent.Make(this, gEventID.SpareLightOn, new DigitalStateArgs() { State = value }));
                }
            }
        }

        private void SpareLightOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                _SpareLightOn = Args.State;
                NotifyPropertyChanged(nameof(SpareLightOn));
            }
        }

        #endregion Lights

        #region Canisters

        public eDigitalState Canister0Closed { get; set; } = eDigitalState.Unknown;
        private void Canister0ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister0Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister0Closed));
        }

        public eDigitalState Canister1Closed { get; set; } = eDigitalState.Unknown;
        private void Canister1ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister1Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister1Closed));
        }

        public eDigitalState Canister2Closed { get; set; } = eDigitalState.Unknown;
        private void Canister2ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister2Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister2Closed));
        }

        public eDigitalState Canister3Closed { get; set; } = eDigitalState.Unknown;
        private void Canister3ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister3Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister3Closed));
        }

        public eDigitalState Canister4Closed { get; set; } = eDigitalState.Unknown;
        private void Canister4ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister4Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister4Closed));
        }

        public eDigitalState Canister5Closed { get; set; } = eDigitalState.Unknown;
        private void Canister5ClosedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Canister5Closed = Args.State;
            NotifyPropertyChanged(nameof(Canister5Closed));
        }

        #endregion Canisters

        #region Buttons

        public eDigitalState Button1Pressed { get; set; } = eDigitalState.Unknown;
        private void Button1PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button1Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button1Pressed));
        }

        public eDigitalState Button2Pressed { get; set; } = eDigitalState.Unknown;
        private void Button2PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button2Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button2Pressed));
        }

        public eDigitalState Button3Pressed { get; set; } = eDigitalState.Unknown;
        private void Button3PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button3Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button3Pressed));
        }

        public eDigitalState Button4Pressed { get; set; } = eDigitalState.Unknown;
        private void Button4PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button4Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button4Pressed));
        }

        public eDigitalState Button5Pressed { get; set; } = eDigitalState.Unknown;
        private void Button5PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button5Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button5Pressed));
        }

        public eDigitalState Button6Pressed { get; set; } = eDigitalState.Unknown;
        private void Button6PressedHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            Button6Pressed = Args.State;
            NotifyPropertyChanged(nameof(Button6Pressed));
        }

        #endregion Buttons

        #region IDescribe

        protected log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            return typeof(IOBoardViewModel).Name;
        }

        #endregion IDescribe

        #region INotifyPropertyChanged Members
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

        /// <summary>
        /// Raised when a property on this object has a new value.
        /// </summary>
        public new event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises this object's PropertyChanged event.
        /// </summary>
        /// <param name="propertyName">The property that has a new value.</param>
        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion // INotifyPropertyChanged Members

        public void Dispose()
        {

        }

        #region Commands
        private void ConfigureTemperatureAdvancePanelCommands()
        {
            _InnerBedHeaterOnOff = new DelegateCommand(async p => await InnerBedHeaterOnOffMethod(), (object o) => true);
            _InnerBedHeaterSetTemp = new DelegateCommand(async p => await InnerBedHeaterSetTempMethod(p), (object o) => true);

            _OuterBedHeaterOnOff = new DelegateCommand(async p => await OuterBedHeaterOnOffMethod(), (object o) => true);
            _OuterBedHeaterSetTemp = new DelegateCommand(async p => await OuterBedHeaterSetTempMethod(p), (object o) => true);

            _Infrared1HeaterOnOff = new DelegateCommand(async p => await Infrared1HeaterOnOffMethod(), (object o) => true);
            _Infrared1HeaterSetTemp = new DelegateCommand(async p => await Infrared1HeaterSetTempMethod(p), (object o) => true);

            _Infrared2HeaterOnOff = new DelegateCommand(async p => await Infrared2HeaterOnOffMethod(), (object o) => true);
            _Infrared2HeaterSetTemp = new DelegateCommand(async p => await Infrared2HeaterSetTempMethod(p), (object o) => true);

           
        }

        public ICommand InnerBedHeaterOnOff => _InnerBedHeaterOnOff;
        private DelegateCommand _InnerBedHeaterOnOff;

        public ICommand InnerBedHeaterSetTemp => _InnerBedHeaterSetTemp;
        private DelegateCommand _InnerBedHeaterSetTemp;

        public ICommand OuterBedHeaterOnOff => _OuterBedHeaterOnOff;
        private DelegateCommand _OuterBedHeaterOnOff;

        public ICommand OuterBedHeaterSetTemp => _OuterBedHeaterSetTemp;
        private DelegateCommand _OuterBedHeaterSetTemp;

        public ICommand Infrared1HeaterOnOff => _Infrared1HeaterOnOff;
        private DelegateCommand _Infrared1HeaterOnOff;

        public ICommand Infrared1HeaterSetTemp => _Infrared1HeaterSetTemp;
        private DelegateCommand _Infrared1HeaterSetTemp;

        public ICommand Infrared2HeaterOnOff => _Infrared2HeaterOnOff;
        private DelegateCommand _Infrared2HeaterOnOff;

        public ICommand Infrared2HeaterSetTemp => _Infrared2HeaterSetTemp;
        private DelegateCommand _Infrared2HeaterSetTemp;
        #endregion

        #region CommandMethods

        private async Task InnerBedHeaterOnOffMethod()
        {
            try {
                await _advanceServiceClient.TurnInnerBedHeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = InnerBedHeaterEnabled });
            } catch { }
        }

        private async Task InnerBedHeaterSetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                await _advanceServiceClient.setInnerBedTemperatureAsync( new API.gRPC.SetTemperature(){ NewTemperature= newTemp });
            }
            catch { }
        }

        private async Task OuterBedHeaterOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnOuterBedHeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = OuterBedHeaterEnabled });
                InfraredHeater1Enabled = OuterBedHeaterEnabled;
                InfraredHeater2Enabled = OuterBedHeaterEnabled;
                await Infrared1HeaterOnOffMethod();
                await Infrared1HeaterOnOffMethod();
            }
            catch { }
        }

        private async Task OuterBedHeaterSetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                //We use the maintenace method to calculate the offsets
                await _maintenanceServiceClient.SetChamberTemperatureAsync(new TemperatureRequest() { Temperature = newTemp });
                //await _advanceServiceClient.setOuterBedTemperatureAsync(new API.gRPC.SetTemperature() { NewTemperature = newTemp });
            }
            catch { }
        }

        private async Task Infrared1HeaterOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnChamberHeater1HeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = InfraredHeater1Enabled });
            }
            catch { }
        }

        private async Task Infrared1HeaterSetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                await _advanceServiceClient.setChamberHeater1TemperatureAsync(new API.gRPC.SetTemperature() { NewTemperature = newTemp });
            }
            catch { }
        }

        private async Task Infrared2HeaterOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnChamberHeater2HeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = InfraredHeater2Enabled });
            }
            catch { }
        }

        private async Task Infrared2HeaterSetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                await _advanceServiceClient.setChamberHeater2TemperatureAsync(new API.gRPC.SetTemperature() { NewTemperature = newTemp });
            }
            catch { }
        }

        #endregion

    }
}
