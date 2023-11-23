using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public class CanisterStatusViewModel : INotifyPropertyChanged
    {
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

        private bool ConvertByteToBitAddres(int byteToConvert, int bitToReturn)
        {
            int mask = 1 << bitToReturn;
            return (byteToConvert & mask) == mask;
        }

        private void ParseVendorState() {
            SetProperty(ref _AtTargetPosition , ConvertByteToBitAddres(_VendorState, 0), "AtTargetPosition");
            SetProperty(ref _StepsActive, ConvertByteToBitAddres(_VendorState, 1), "StepsActive");
            SetProperty(ref _AtTargetVelocity, ConvertByteToBitAddres(_VendorState, 2), "AtTargetVelocity");
            SetProperty(ref _MoveDirection, ConvertByteToBitAddres(_VendorState, 3), "MoveDirection");
            SetProperty(ref _MotorInFault, ConvertByteToBitAddres(_VendorState, 4), "MotorInFault");
            SetProperty(ref _Enabled, ConvertByteToBitAddres(_VendorState, 5), "Enabled");
            SetProperty(ref _PositionalMove, ConvertByteToBitAddres(_VendorState, 6), "PositionalMove");
            SetProperty(ref _HlfbState, ConvertByteToBitAddres(_VendorState, 7), "HlfbState");
            SetProperty(ref _AlertsPresent, ConvertByteToBitAddres(_VendorState, 8), "AlertsPresent");
            var isReady = ConvertByteToBitAddres(_VendorState, 9) | ConvertByteToBitAddres(_VendorState, 10) | ConvertByteToBitAddres(_VendorState, 11);
            SetProperty(ref _ReadyState, isReady, "ReadyState");
            SetProperty(ref _Triggering, ConvertByteToBitAddres(_VendorState, 12), "Triggering");
            SetProperty(ref _InPositiveLimit, ConvertByteToBitAddres(_VendorState, 13), "InPositiveLimit");
            SetProperty(ref _InNegativeLimit, ConvertByteToBitAddres(_VendorState, 14), "InNegativeLimit");
            SetProperty(ref _InEStopSensor, ConvertByteToBitAddres(_VendorState, 15), "InEStopSensor");
           
        }

        private int _VendorState;
        public int VendorState
        {
            get => _VendorState;
            set { SetProperty(ref _VendorState, value); ParseVendorState(); }
        }


        private string _Status;
        public string Status
        {
            get => _Status;
            set => SetProperty(ref _Status, value);
        }

        private double _Torque;
        public double Torque
        {
            get => _Torque;
            set => SetProperty(ref _Torque, value);
        }

        private bool _HeadSensor;
        public bool HeadSensor
        {
            get => _HeadSensor;
            set => SetProperty(ref _HeadSensor, value);
        }


        private bool _AtTargetPosition;
        public bool AtTargetPosition
        {
            get => _AtTargetPosition;
        }

        private bool _StepsActive;
        public bool StepsActive
        {
            get => _StepsActive;
        }

        private bool _AtTargetVelocity;
        public bool AtTargetVelocity
        {
            get => _AtTargetVelocity;

        }

        private bool _MoveDirection;
        public bool MoveDirection
        {
            get => _MoveDirection;

        }

        private bool _MotorInFault;
        public bool MotorInFault
        {
            get => _MotorInFault;

        }

        private bool _Enabled;
        public bool Enabled
        {
            get => _Enabled;

        }

        private bool _PositionalMove;
        public bool PositionalMove
        {
            get => _PositionalMove;

        }

        private bool _HlfbState;
        public bool HlfbState
        {
            get => _HlfbState;

        }

        private bool _AlertsPresent;
        public bool AlertsPresent
        {
            get => _AlertsPresent;

        }

        private bool _ReadyState;
        public bool ReadyState
        {
            get => _ReadyState;

        }

        private bool _Triggering;
        public bool Triggering
        {
            get => _Triggering;

        }

        private bool _InPositiveLimit;
        public bool InPositiveLimit
        {
            get => _InPositiveLimit;

        }

        private bool _InNegativeLimit;
        public bool InNegativeLimit
        {
            get => _InNegativeLimit;

        }

        private bool _InEStopSensor;
        public bool InEStopSensor
        {
            get => _InEStopSensor;

        }

    }
}
