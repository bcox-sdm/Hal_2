using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public  class CanisterStatusPageViewModel : INotifyPropertyChanged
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

        public CanisterStatusPageViewModel() {
            CanisterStatus = new CanisterStatusViewModel[4];
            CanisterStatus[0] = new CanisterStatusViewModel();
            CanisterStatus[1] = new CanisterStatusViewModel();
            CanisterStatus[2] = new CanisterStatusViewModel();
            CanisterStatus[3] = new CanisterStatusViewModel();

            GatedEventBase.Subscribe(CommonEvents.CanisterStatus, CanisterStatusHandler);
            GatedEventBase.Subscribe(CommonEvents.CanisterHeadStatus, CanisterHeadStatusHandler);
            GatedEventBase.Subscribe(CommonEvents.CanisterTorque, CanisterTorqueHandler);
            GatedEventBase.Subscribe(CommonEvents.CanisterVendorState, CanisterVendorStateHandler);


        }

        private void CanisterVendorStateHandler(IDescribe Sender, GatedEventBase ThisEvent, IntIntArgs Args)
        {
            CanisterStatus[Args.I].VendorState = Args.I2;
        }

        private void CanisterTorqueHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            CanisterStatus[Args.I].Torque = Args.D;
        }
        private void CanisterHeadStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, IntBoolArgs Args)
        {
            CanisterStatus[Args.I*2].HeadSensor = Args.B;
            CanisterStatus[(Args.I * 2)+1].HeadSensor = Args.B;
        }

        private void CanisterStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, IntIntArgs Args)
        {
            CanisterStatus[Args.I].Status = ((CanisterState)Args.I2).ToString();
        }

        private CanisterStatusViewModel[] _CanisterStatus;
        public CanisterStatusViewModel[] CanisterStatus
        {
            get => _CanisterStatus;
            set => SetProperty(ref _CanisterStatus, value);
        }
    }
}
