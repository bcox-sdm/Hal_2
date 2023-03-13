using Essentium3D.FilamentBuffer.Enums;
using Stateless;

namespace Essentium3D.FilamentBuffer.Models
{
    public class CanisterStateMachine : StateMachine<CanisterState, CanisterTriggers>
    {
        private uint _canisterNum;
        private Func<uint, bool> _preloadSensor;
        private Func<uint, bool> _toolheadLoadSensor;

        public CanisterStateMachine(CanisterState initialState, uint canisterNum, Func<uint, bool> preloadSensor, Func<uint, bool> loadSensor) : base(initialState)
        {
            _preloadSensor = preloadSensor;
            _toolheadLoadSensor = loadSensor;
            _canisterNum = canisterNum;

            ConfigEmpty();
            ConfigPreloaded();
            ConfigLoaded();
            ConfigLoading();
            ConfigPrinting();
            ConfigAutoMode();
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
                .PermitIf(CanisterTriggers.Load, CanisterState.Loaded, () => !IsToolheadLoaded);
        }

        private void ConfigLoaded()
        {
            this.Configure(CanisterState.Loaded)
                .Permit(CanisterTriggers.Unload, CanisterState.Empty)
                .PermitIf(CanisterTriggers.StartAuto, CanisterState.AutoMode, () => IsToolheadLoaded);
        }


        private void ConfigLoading()
        {
            this.Configure(CanisterState.Loading)
                .PermitIf(CanisterTriggers.StopLoading, CanisterState.Loaded, () => IsToolheadLoaded);
        }

        private void ConfigPrinting()
        {
            this.Configure(CanisterState.Print)
                .PermitIf(CanisterTriggers.Load, CanisterState.Print);
        }

        private void ConfigAutoMode()
        {
            this.Configure(CanisterState.AutoMode)
                .Permit(CanisterTriggers.StopAuto, CanisterState.Loaded);
        }


    }
}
