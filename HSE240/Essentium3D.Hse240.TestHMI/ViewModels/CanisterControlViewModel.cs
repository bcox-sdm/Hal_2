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

        int _id; 
        private readonly AdvanceServiceClient _client;
        public CanisterControlViewModel(AdvanceServiceClient client, int id)
        {
            _client = client;
            _id = id;
        }


        private string _Description;
        public string Description
        {
            get => _Description;
            set => SetProperty(ref _Description, value);
        }

        private string _State;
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
        public bool PreloadSensor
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
    }
}
