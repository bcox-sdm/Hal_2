using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using System;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    class BedMappingStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static bool BedMappingDone = false;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.BED_MAPPING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .Permit(MainTrigger.Halt, MainState.STANDBY)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In BedMapping OnEntry");

            // Start Auto Bed Leveling thread
            Task.Run(() => BedMap());
        }

        private static void BedMap()
        {
            BedMappingDone = false;

            if (!_product.IsSynchronized())
            {
                Logger.WriteLine("Axes not synced, error");
                if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                {
                    _product.AbortCalibrationRoutine();
                    _machine.Fire(MainTrigger.CriticalError);
                }
                return;
            }

            try
            {
                _product.ToolHeads[0].Z.SetPositionLimits(_product.ToolHeads[0].Z.MinPositionLimit, _product.ToolHeads[0].Z.MaxPositionLimit);
                _product.CurrentToolHead.Extruder.Disable();
                _product.BedMapping(toolHead: (int)_product.CurrentToolHead.ID);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"Error OnEntry of BedLevel Routine {ex}");
                _product.StopAll();
                _machine.Fire(MainTrigger.CriticalError);
            }

            BedMappingDone = true;

            _machine.Fire(MainTrigger.GoToStandby);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In BedMapping OnExit");
            _product.StopAll();
        }
    }
}
