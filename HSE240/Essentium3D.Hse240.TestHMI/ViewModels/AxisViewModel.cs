using EnumsNET;
using Essentium3D.Agito.Domain;
using Essentium3D.DesktopApps.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Essentium3D.Hse240.TestHMI.ViewModels  
{
    public class AxisViewModel : INotifyPropertyChanged
    {
        public AxisViewModel(string axisDescription)
        {
            Description = axisDescription;
        }

        #region Axis Properties

        private string _Description = "";
        public string Description
        {
            get => _Description;
            set { SetProperty(ref _Description, value);

            }
        }

        private double _Position;
        public double Position
        {
            get => _Position;
            set => SetProperty(ref _Position, value);
        }

        public string HomingStatStr => HomingStat == HomingStatType.HomeSuccessful ? "Homed" : HomingStat.ToString();
        public string HomingStatDesc => HomingStat.AsString(EnumFormat.Description);

        private HomingStatType _HomingStat;
        public HomingStatType HomingStat
        {
            get => _HomingStat;
            set
            {
                SetProperty(ref _HomingStat, value);
                NotifyPropertyChanged(nameof(HomingStatStr));
                NotifyPropertyChanged(nameof(HomingStatDesc));
            }
        }

        private int _CommStat;
        public int CommStat
        {
            get => _CommStat;
            set => SetProperty(ref _CommStat, value);
        }

        public string ErrorMapStr
        {
            get
            {
                if(Description == "E")
                    return "NA";
                return _ErrorMap.ToString();
            }
        }
           

        private MapType _ErrorMap;
        public MapType ErrorMap
        {
            get => _ErrorMap;
            set
            {
                SetProperty(ref _ErrorMap, value);
                NotifyPropertyChanged(nameof(ErrorMapStr));
            }
        }

        private double _PositionError;
        public double PositionError
        {
            get => _PositionError;
            set => SetProperty(ref _PositionError, value);
        }

        private double _Velocity;
        public double Velocity
        {
            get => _Velocity;
            set => SetProperty(ref _Velocity, value);
        }

        private double _Current;
        public double Current
        {
            get => _Current;
            set => SetProperty(ref _Current, Math.Round(value,2));
        }

        private string _MotorOnStr = "";
        public string MotorOnStr
        {
            get => _MotorOnStr;
            set => SetProperty(ref _MotorOnStr, value);
        }

        private bool _MotorOn = false;
        public bool MotorOn
        {
            get => _MotorOn;
            set => SetProperty(ref _MotorOn, value);
        }

        private string _FaultStr = "";
        public string FaultStr
        {
            get => _FaultStr;
            set => SetProperty(ref _FaultStr, value);
        }

        private string _FaultLongStr = "";
        public string FaultLongStr
        {
            get => _FaultLongStr;
            set => SetProperty(ref _FaultLongStr, value);
        }

        private StatReg LastLimitsValue = StatReg.NO_STATUS;
        public bool LimitsChecked => (LastLimitsValue != StatReg.NO_STATUS);
        public string LimitsStr => (LimitsChecked ? LastLimitsValue.ToString() : "None");

        private StatReg LastI2TLimitValue = StatReg.NO_STATUS;
        public bool I2LimitChecked => (LastI2TLimitValue & StatReg.I2T_CURR_LIMIT) != StatReg.NO_STATUS;

        private StatReg LastWarningsChecked = StatReg.NO_STATUS;
        public bool WarningsChecked => (LastWarningsChecked & StatReg.OTHER_WARNING_1) != StatReg.NO_STATUS;

        private StatReg LastSaturationValue = StatReg.NO_STATUS;
        public bool SaturationChecked => (LastSaturationValue != StatReg.NO_STATUS);
        public string SaturationStr => (SaturationChecked ? LastSaturationValue.ToString() : "None");

        public void ProcessStatusRegister(StatReg value)
        {
            StatReg newValue = value & (StatReg.REV_LIMIT | 
                                        StatReg.FWD_LIMIT | 
                                        StatReg.REV_POS_REF_LIMIT | 
                                        StatReg.FWD_POS_REF_LIMIT);
            if (newValue != LastLimitsValue)
            {
                LastLimitsValue = newValue;
                NotifyPropertyChanged(nameof(LimitsChecked));
                NotifyPropertyChanged(nameof(LimitsStr));
            }

            newValue = value & StatReg.I2T_CURR_LIMIT;
            if (newValue != LastI2TLimitValue)
            {
                LastI2TLimitValue = newValue;
                NotifyPropertyChanged(nameof(I2LimitChecked));
            }

            newValue = value & StatReg.OTHER_WARNING_1;
            if (newValue != LastWarningsChecked)
            {
                LastI2TLimitValue = newValue;
                NotifyPropertyChanged(nameof(WarningsChecked));
            }

            newValue = value & (StatReg.CURR_SATURATION_ACTIVE | 
                                StatReg.VEL_SATURATION_ACTIVE | 
                                StatReg.VOL_SATURATION_ACTIVE);
            if (newValue != LastSaturationValue)
            {
                LastSaturationValue = newValue;
                NotifyPropertyChanged(nameof(SaturationChecked));
                NotifyPropertyChanged(nameof(SaturationStr));
            }
        }

        private string _MotionReasonStr = "";
        public string MotionReasonStr
        {
            get => _MotionReasonStr;
            set => SetProperty(ref _MotionReasonStr, value);
        }

        private string _MotionReasonLongStr = "";
        public string MotionReasonLongStr
        {
            get => _MotionReasonLongStr;
            set => SetProperty(ref _MotionReasonLongStr, value);
        }

        private string _MotionStatusStr = "";
        public string MotionStatusStr
        {
            get => _MotionStatusStr;
            set => SetProperty(ref _MotionStatusStr, value);
        }

        private string _MotionStatusLongStr = "";
        public string MotionStatusLongStr
        {
            get => _MotionStatusLongStr;
            set => SetProperty(ref _MotionStatusLongStr, value);
        }

        //  Note that we could define a separate view model for heater properties, but a lot are shared between the axis and heater
        //  and processing is easier this way for a small penalty in memory used by properties not shared

        #endregion Axis Properties

        #region Heater Properties

        private double _Temperature;
        public double Temperature
        {
            get => _Temperature;
            set => SetProperty(ref _Temperature, value);
        }

        private double _TargetTemperature;
        public double TargetTemperature
        {
            get => _TargetTemperature;
            set => SetProperty(ref _TargetTemperature, value);
        }

        private int _PartFanDuty;
        public int PartFanDuty
        {
            get => _PartFanDuty;
            set => SetProperty(ref _PartFanDuty, value);
        }

        private string _PartFanEnableStr = "";
        public string PartFanEnableStr
        {
            get => _PartFanEnableStr;
            set => SetProperty(ref _PartFanEnableStr, value);
        }

        #endregion Heater Properties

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

    }
}
