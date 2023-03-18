using Essentium3D.FilamentBuffer.Enums;
using Stateless;

namespace Essentium3D.FilamentBuffer.Models
{
    public class CanisterStateMachine : StateMachine<CanisterState, CanisterTriggers>
    {
        private int _canisterNum;
        private Func<int, bool> _preloadSensor;
        private Func<int, bool> _toolheadLoadSensor;

        public CanisterStateMachine(CanisterState initialState, int canisterNum, Func<int, bool> preloadSensor, Func<int, bool> loadSensor) : base(initialState)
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
        }

        public bool IsPreloaded
        {
            get => _preloadSensor(_canisterNum);
        }

        public bool IsToolheadLoaded
        {
            get => _toolheadLoadSensor(_canisterNum);
        }


        private void ConfigEmpty()
        {
            this.Configure(CanisterState.Empty)
                .PermitIf(CanisterTriggers.Preload, CanisterState.Preloaded, () => IsPreloaded);
        }

        private void ConfigPreloaded()
        {
            this.Configure(CanisterState.Preloaded)
                .Permit(CanisterTriggers.Unload, CanisterState.Empty)
                .PermitIf(CanisterTriggers.Load, CanisterState.Loading, () => !IsToolheadLoaded);
        }

        private void ConfigLoaded()
        {
            this.Configure(CanisterState.Loaded)
                .Permit(CanisterTriggers.Unload, CanisterState.Unloading)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError)
                .PermitIf(CanisterTriggers.StartAuto, CanisterState.AutoMode, () => IsToolheadLoaded);
        }

        private void ConfigRunOutError()
        {
            this.Configure(CanisterState.RunOutError)
                .Permit(CanisterTriggers.Unload, CanisterState.Unloading);
        }


        private void ConfigLoading()
        {
            this.Configure(CanisterState.Loading)
                .PermitIf(CanisterTriggers.LoadDone, CanisterState.Loaded, () => IsToolheadLoaded)
                .PermitIf(CanisterTriggers.StopLoading, CanisterState.Loaded)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError);
        }


        private void ConfigUnLoading()
        {
            this.Configure(CanisterState.Unloading)
                .PermitIf(CanisterTriggers.UnloadDone, CanisterState.Empty, () => !IsPreloaded);
        }


        private void ConfigAutoMode()
        {
            this.Configure(CanisterState.AutoMode)
                .Permit(CanisterTriggers.StopAuto, CanisterState.Loaded)
                .Permit(CanisterTriggers.Runout, CanisterState.RunOutError);
        }


    }
}
