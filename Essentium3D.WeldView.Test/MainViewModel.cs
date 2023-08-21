using Common.Events;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Essentium3D.WeldView;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows;

namespace Essentium3D.WeldView.Test
{

    public class MainViewModel : IDescribe, INotifyPropertyChanged
    {
        WeldView WView = new WeldView();

        public MainViewModel()
        {
        }

        private bool _RollingFrameRateEnabled;
        public bool RollingFrameRateEnabled
        {
            get
            {
                return _RollingFrameRateEnabled;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.RollingFrameRateEnabled, new BoolArgs() {B = value}));
            }
        }

        private void RollingFrameRateEnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _RollingFrameRateEnabled = Args.B;
            OnPropertyChanged(nameof(RollingFrameRateEnabled));
        }

        private bool _ShutterMode;
        public bool ShutterMode
        {
            get
            {
                return _ShutterMode;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.ShutterMode, new BoolArgs() {B = value}));
            }
        }

        private void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _ShutterMode = Args.B;
            OnPropertyChanged(nameof(ShutterMode));
        }

        private double _eccentricity;

        public double Eccentricity
        {
            get
            {
                return _eccentricity;
            }
            set
            {
                _eccentricity = value;
                OnPropertyChanged();
            }
        }

        private int _holeCount;

        public int HoleCount
        {
            get
            {
                return _holeCount;
            }
            set
            {
                _holeCount = value;
                OnPropertyChanged();
            }
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return "WeldViewTest"; }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
