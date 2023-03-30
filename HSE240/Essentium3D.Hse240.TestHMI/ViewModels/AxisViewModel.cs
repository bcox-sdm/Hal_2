using Essentium3D.Agito.Domain;
using Essentium3D.DesktopApps.Domain;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace Essentium3D.Hse240.TestHMI.ViewModels  
{
    public class AxisViewModel : ViewModelBase, INotifyPropertyChanged
    {
        public AxisViewModel(string axisDescription)
        {
            Description = axisDescription;
        }

        #region Properties

        private string _Description = "";
        public string Description
        {
            get => _Description;
            set => SetProperty(ref _Description, value);
        }

        private double _Position;
        public double Position
        {
            get => _Position;
            set => SetProperty(ref _Position, value);
        }

        public string IsErrorMappedStr => (_IsErrorMapped ? "On" : "Off");

        private bool _IsErrorMapped;
        public bool IsErrorMapped
        {
            get => _IsErrorMapped;
            set
            {
                SetProperty(ref _IsErrorMapped, value);
                NotifyPropertyChanged(nameof(IsErrorMappedStr));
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
            set => SetProperty(ref _Current, value);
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

        private bool _LimitsChecked;
        public bool LimitsChecked
        {
            get => _LimitsChecked;
            set => SetProperty(ref _LimitsChecked, value);
        }

        private string _LimitsStr = "";
        public string LimitsStr
        {
            get => _LimitsStr;
            set => SetProperty(ref _LimitsStr, value);
        }

        private StatReg LastLimitsValue = 0;
        public void ProcessStatusRegister(StatReg value)
        {
            StatReg newValue = value & (StatReg.REV_LIMIT | 
                                        StatReg.FWD_LIMIT | 
                                        StatReg.REV_POS_REF_LIMIT | 
                                        StatReg.FWD_POS_REF_LIMIT);
            if (newValue != LastLimitsValue)
            {
                LastLimitsValue = newValue;
                LimitsChecked = (newValue != 0);
                LimitsStr = newValue.ToString();
            }

        }
        //<StackPanel Grid.Row="10" Orientation= "Horizontal" >
        //    < CheckBox Content= "{Binding LimitsChecked}" ToolTip= "{Binding LimitsStr}" IsHitTestVisible= "False" Focusable= "False" />
        //    < Label Content= " / " />
        //    < CheckBox Content= "{Binding I2LimitChecked}" ToolTip= "{Binding I2LimitStr}" IsHitTestVisible= "False" Focusable= "False" />
        //</ StackPanel >
        //< StackPanel Grid.Row= "11" Orientation= "Horizontal" >
        //    < CheckBox Content= "{Binding WarningsChecked}" ToolTip= "{Binding WarningsStr}" IsHitTestVisible= "False" Focusable= "False" />
        //    < Label Content= " / " />
        //    < CheckBox Content= "{Binding SaturationChecked}" ToolTip= "{Binding SaturationStr}" IsHitTestVisible= "False" Focusable= "False" />
        //</ StackPanel >

        #endregion Properties

        #region INotifyPropertyChanged Members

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
