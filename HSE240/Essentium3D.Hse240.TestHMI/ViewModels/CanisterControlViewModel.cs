using Essentium3D.DesktopApps.Domain;
using Essentium3D.SmartFeeder.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public class CanisterControlViewModel : INotifyPropertyChanged
    {
        #region Property Change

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

        #endregion

        #region Private members
        int _id; 
        private readonly AdvanceServiceClient _client;

        #endregion

        #region Ctor
        public CanisterControlViewModel(AdvanceServiceClient client, int id)
        {
            _client = client;
            _id = id;

            switch (id)
            {
                case 0:
                    Description = "T0-A";
                    break;
                case 1:
                    Description = "T0-B";
                    break;
                case 2:
                    Description = "T1-A";
                    break;
                case 3:
                    Description = "T1-B";
                    break;
                default:
                    Description = "Unidentified";
                    break;
            }

            Steps = 100;

            _JogUp = new DelegateCommand(async p => await JogUpHandler(), (object o) => true);
            _JogDown = new DelegateCommand(async p => await JogDownHandler(), (object o) => true);
            _Stop = new DelegateCommand(async p => await StopHandler(), (object o) => true);
            _MoveSteps = new DelegateCommand(async p => await MoveStepsHandler(), (object o) => true);
            _EnableAuto = new DelegateCommand(async p => await EnableAutoHandler(), (object o) => true);
            _DisableAuto = new DelegateCommand(async p => await DisableAutoHandler(), (object o) => true);
            _Reset = new DelegateCommand(async p => await ResetHandler(), (object o) => true);
            _Update = new DelegateCommand(async p => await UpdateHandler(), (object o) => true);
            _Debug = new DelegateCommand(async p => await DebugHandler(), (object o) => true);
        }

        #endregion

        #region Handler Methods

        private async Task DebugHandler()
        {
            try
            {
                _client.CanisterDebug(new API.gRPC.CanisterRequest() { Id = _id});
                }
            catch { }
        }

        private async Task UpdateHandler()
        {
            try
            {
                _client.CanisterRefresh(new API.gRPC.CanisterRequest() { Id = _id });
            }
            catch { }
        }

        private async Task ResetHandler()
        {
            try
            {
                _client.CanisterReset(new API.gRPC.CanisterRequest() { Id = _id });
            }
            catch { }
        }

        private async Task DisableAutoHandler()
        {
            try
            {
                _client.CanisterAutoMode(new API.gRPC.CanisterRequest() { Id = _id , BoolParam = false});
            }
            catch { }
        }

        private async Task EnableAutoHandler()
        {
            try
            {
                _client.CanisterAutoMode(new API.gRPC.CanisterRequest() { Id = _id, BoolParam = true });
            }
            catch { }
        }

        private async Task MoveStepsHandler()
        {
            try
            {
                _client.CanisterMoveSteps(new API.gRPC.CanisterRequest() { Id = _id, IntParam = Steps });
            }
            catch { }
        }

        private async Task StopHandler()
        {
            try
            {
                _client.CanisterStop(new API.gRPC.CanisterRequest() { Id = _id });
            }
            catch { }
        }

        private async Task JogDownHandler()
        {

            try
            {
                _client.CanisterJog(new API.gRPC.CanisterRequest() { Id = _id, BoolParam = false });
            }
            catch { }
        }

        private async Task JogUpHandler()
        {
            try
            {
                _client.CanisterJog(new API.gRPC.CanisterRequest() { Id = _id, BoolParam = true });
            }
            catch { }
        }

        #endregion

        #region Notify Properties

        private string _Description ="Unidentified";
        public string Description
        {
            get => _Description;
            set => SetProperty(ref _Description, value);
        }

        private string _State = "";
        public string State
        {
            get => _State;
            set => SetProperty(ref _State, value);
        }

        private bool _HeadSensor;
        public bool HeadSensor
        {
            get => _HeadSensor;
            set => SetProperty(ref _HeadSensor, value);
        }


        private bool _PreloadSensor;
        public bool UpperSensor
        {
            get => _PreloadSensor;
            set => SetProperty(ref _PreloadSensor, value);
        }


        private double _Torque;
        public double Torque
        {
            get => _Torque;
            set => SetProperty(ref _Torque, value);
        }


        private double _TorqueSetpoint;
        public double TorqueSetpoint
        {
            get => _TorqueSetpoint;
            set => SetProperty(ref _TorqueSetpoint, value);
        }


        private double _TorqueAvg;
        public double TorqueAvg
        {
            get => _TorqueAvg;
            set => SetProperty(ref _TorqueAvg, value);
        }


        private int _Steps;
        public int Steps
        {
            get => _Steps;
            set => SetProperty(ref _Steps, value);
        }

        #endregion

        #region Commands

        public ICommand JogUp => _JogUp;
        private DelegateCommand _JogUp;

        public ICommand JogDown => _JogDown;
        private DelegateCommand _JogDown;

        public ICommand Stop => _Stop;
        private DelegateCommand _Stop;

        public ICommand MoveSteps => _MoveSteps;
        private DelegateCommand _MoveSteps;

        public ICommand EnableAuto => _EnableAuto;
        private DelegateCommand _EnableAuto;

        public ICommand DisableAuto => _DisableAuto;
        private DelegateCommand _DisableAuto;


        public ICommand Reset => _Reset;
        private DelegateCommand _Reset;


        public ICommand Update => _Update;
        private DelegateCommand _Update;


        public ICommand Debug => _Debug;
        private DelegateCommand _Debug;

        #endregion 
    }
}
