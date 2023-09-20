using Essentium3D.DesktopApps.Domain;
using Essentium3D.SmartFeeder.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.HMI.Models
{
    public class CanisterStatus : ViewModelBase
    {

        private string _CanisterId;
        public string CanisterId
        {
            get => _CanisterId;
            set => SetProperty(ref _CanisterId, value);
        }

        private CanisterState _State;
        public CanisterState State
        {
            get => _State;
            set => SetProperty(ref _State, value);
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


        private int _Status;
        public int Status
        {
            get => _Status;
            set => SetProperty(ref _Status, value);
        }

        private bool _HeadSwitch;
        public bool HeadSwitch
        {
            get => _HeadSwitch;
            set => SetProperty(ref _HeadSwitch, value);
        }

        private double _TorqueAverage;
        public double TorqueAverage
        {
            get => _TorqueAverage;
            set => SetProperty(ref _TorqueAverage, value);
        }


        private double _TorqueSetPoint;
        public double TorqueSetPoint
        {
            get => _TorqueSetPoint;
            set => SetProperty(ref _TorqueSetPoint, value);
        }
    }
}
