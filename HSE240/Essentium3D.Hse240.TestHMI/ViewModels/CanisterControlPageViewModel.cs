using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DesktopApps.Domain;
using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public  class CanisterControlPageViewModel : INotifyPropertyChanged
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

        public CanisterControlPageViewModel(AdvanceServiceClient client) 
        {
            // Initialize Canisters Controls
            _CanisterControl = new CanisterControlViewModel[4];
            CanisterControl[0] = new CanisterControlViewModel(client, 0);
            CanisterControl[1] = new CanisterControlViewModel(client, 1);
            CanisterControl[2] = new CanisterControlViewModel(client, 2);
            CanisterControl[3] = new CanisterControlViewModel(client, 3);

            // Status Events Subscriptions
            GatedEventBase.Subscribe(CommonEvents.CanisterStatus, CanisterStatusHandler);
            GatedEventBase.Subscribe(CommonEvents.CanisterHeadStatus, CanisterHeadStatusHandler);
            GatedEventBase.Subscribe(CommonEvents.CanisterTorque, (s, e, Args) => CanisterControl[Args.I].Torque = Args.D);
            GatedEventBase.Subscribe(CommonEvents.CanisterUpperSensor, (s,e,Args) => CanisterControl[Args.I].UpperSensor = Args.B);
            GatedEventBase.Subscribe(CommonEvents.CanisterTorqueSetpoint, (s, e, Args) => CanisterControl[Args.I].TorqueSetpoint = Args.D);
            GatedEventBase.Subscribe(CommonEvents.CanisterTorqueAverage, (s,e,Args) => CanisterControl[Args.I].TorqueAvg = Args.D);

        }

        private void CanisterStatusHandler(IDescribe sender, GatedEventWithArgs<IntIntArgs> ThisEvent, IntIntArgs Args)
        {
            CanisterControl[Args.I].State = ((CanisterState)Args.I2).ToString();
        }

        #region Event Handlers


        private void CanisterHeadStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, IntBoolArgs Args)
        {
            CanisterControl[Args.I*2].HeadSensor = Args.B;
            CanisterControl[(Args.I * 2)+1].HeadSensor = Args.B;
        }


        #endregion

        private CanisterControlViewModel[] _CanisterControl;
        public CanisterControlViewModel[] CanisterControl
        {
            get => _CanisterControl;
            set => SetProperty(ref _CanisterControl, value);
        }
    }
}
