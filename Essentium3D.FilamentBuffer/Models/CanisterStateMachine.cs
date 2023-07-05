using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using Essentium3D.SmartFeeder.Enums;
using Microsoft.Extensions.Logging;
using Stateless;
using smartFeeder = Essentium3D.SmartFeeder.Models.ClearCoreSmartFeeder;
using log4net;

namespace Essentium3D.SmartFeeder.Models
{
    public class CanisterStateMachine : StateMachine<CanisterState, CanisterTriggers> , IDescribe
    {
        private int _canisterNum;
        private Func<int, bool> _preloadSensor;
        private Func<int, bool> _toolheadLoadSensor;
        private CanisterState _reportState;

        /// <summary>
        /// If set to true, all permitIf dependant of the HeadSwitch will be permitted
        /// </summary>
        internal bool IgnoreHeadSwitch { get; set; }

        public CanisterStateMachine(int canisterNum, Func<int, bool> preloadSensor, Func<int, bool> loadSensor, ref CanisterState ReportState) : base(ReportState)
        {
            _preloadSensor = preloadSensor;
            _toolheadLoadSensor = loadSensor;
            _canisterNum = canisterNum;
            

            ConfigEmpty();
            ConfigPreloaded();
            ConfigLoaded();
            ConfigLoading();
            ConfigAutoMode();
            ConfigUnLoading();
            ConfigRunOutError();
            ConfigJogging();
            OnTransitioned(OnCanisterStateTransition);
        }


        private void OnCanisterStateTransition(Transition obj)
        {

            GatedEventWithArgs<IntIntArgs> Trigerredevent = AppEvents.CanisterStatus;
            CommonEvents.Processor.AddTask(new TaskEvent(this, Trigerredevent, new IntIntArgs() { I=_canisterNum, I2= (int)obj.Destination }));
            smartFeeder.Log?.LogDebug($"Canister {_canisterNum} State Transition| Source:{obj.Source}| Trigger:{obj.Trigger} | Destination:{obj.Destination}");
           
        }

        public bool IsPreloaded
        {
            get => _preloadSensor(_canisterNum);
        }

        public bool IsToolheadLoaded
        {
            get => _toolheadLoadSensor(_canisterNum);
        }

        public ILog log => CommonEvents.log;

        private void ConfigEmpty()
        {
            Configure(CanisterState.Empty)
                .Permit(CanisterTriggers.Jog, CanisterState.Jogging)
                .Ignore(CanisterTriggers.Stop)
                .PermitIf(CanisterTriggers.Preload, CanisterState.Preloaded);
        }

        private void ConfigPreloaded()
        {
            Configure(CanisterState.Preloaded)
                .Permit(CanisterTriggers.Unload, CanisterState.Unloading)
                .Permit(CanisterTriggers.Runout, CanisterState.Empty)
                .Ignore(CanisterTriggers.Stop)
                .PermitReentry(CanisterTriggers.Preload)
                .Permit(CanisterTriggers.Jog, CanisterState.Jogging)
                .PermitIf(CanisterTriggers.Load, CanisterState.Loading, () => !IsToolheadLoaded && IsPreloaded );
        }

        private void ConfigLoaded()
        {
            Configure(CanisterState.Loaded)
                .Permit(CanisterTriggers.Unload, CanisterState.Unloading)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError)
                .Ignore(CanisterTriggers.Stop)
                .Ignore(CanisterTriggers.LoadDone)
                .Ignore(CanisterTriggers.Preload)
                .Permit(CanisterTriggers.Jog, CanisterState.Jogging)
                .PermitIf(CanisterTriggers.StartAuto, CanisterState.AutoMode);
        }

        private void ConfigRunOutError()
        {
            Configure(CanisterState.RunOutError)
                .Ignore(CanisterTriggers.Stop)
                .Ignore(CanisterTriggers.Runout)
                .Permit(CanisterTriggers.Unload, CanisterState.Unloading)
                .Permit(CanisterTriggers.StartAuto, CanisterState.AutoMode);
        }


        private void ConfigLoading()
        {
            Configure(CanisterState.Loading)
                .PermitIf(CanisterTriggers.LoadDone, CanisterState.Loaded)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Loaded, () => IsToolheadLoaded)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Preloaded, () => IsPreloaded && !IsToolheadLoaded)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError)
                .Ignore(CanisterTriggers.Preload);
        }


        private void ConfigUnLoading()
        {
            Configure(CanisterState.Unloading)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Empty, () => !IsPreloaded)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Preloaded, () => IsPreloaded && !IsToolheadLoaded)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Loaded, () => IsPreloaded && IsToolheadLoaded)
                .PermitIf(CanisterTriggers.UnloadDone, CanisterState.Empty)
                .PermitIf(CanisterTriggers.Runout, CanisterState.Empty);

        }


        private void ConfigAutoMode()
        {
            Configure(CanisterState.AutoMode)
                .Ignore(CanisterTriggers.Stop)
                .Permit(CanisterTriggers.StopAuto, CanisterState.Loaded)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError);
        }

        private void ConfigJogging()
        {
            Configure(CanisterState.Jogging)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Loaded, () => IsPreloaded && (IgnoreHeadSwitch || IsToolheadLoaded) )
                .PermitIf(CanisterTriggers.Stop, CanisterState.Preloaded, () => IsPreloaded && !IsToolheadLoaded)
                .PermitIf(CanisterTriggers.Stop, CanisterState.Empty, () => !IsPreloaded);

        }

        public string Describe(string Preface = "")
        {
            return $"{Preface} _CanisterStateMachine";
        } 
    }
}
