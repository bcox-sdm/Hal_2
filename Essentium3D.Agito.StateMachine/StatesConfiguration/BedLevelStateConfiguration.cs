using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    class BedLevelStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static Task _task;

        public static bool ABLDone = false;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.BED_LEVELING)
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
            Logger.WriteLine("In BedLevel OnEntry");

            // Start Auto Bed Leveling thread
            Task.Run(() => BedLevel());
        }

        private static void BedLevel()
        {
            try
            {
                _product.ToolHeads[0].Heater.Enable();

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

                // wait for hozzle heat up or cool down
                while (Math.Abs(_product.ToolHeads[0].Heater.GetTemp() - _product.ToolHeads[0].Heater.GetSetPoint()) > 10.0)
                {
                    if (_product.IsAborted)
                    {
                        _product.AbortCalibrationRoutine();
                        return;
                    }
                }

                _product.ToolHeads[0].Z.SetPositionLimits(_product.ToolHeads[0].Z.MinPositionLimit, _product.ToolHeads[0].Z.MaxPositionLimit);
                _product.ToolHeads[0].Extruder.Disable();

                if (_product.IsHse240())
                {
                    _task = Task.Run(() => (_product as IHse240).BedHomeRoughTouch());

                    // TODO: Implement equivalent for 240
                    //Thread.Sleep(50);

                    //ABLDone = false;

                    //while (_product.IsABLActive)
                    //{
                    //    if (_product.IsAborted)
                    //    {
                    //        _product.AbortCalibrationRoutine();
                    //        return;
                    //    }
                    //    Thread.Sleep(100);
                    //}
                }
                else if (_product.IsHse280())
                {
                    _task = Task.Run(() => (_product as IHse280).AutoBedLevel());

                    Thread.Sleep(50);

                    ABLDone = false;

                    while ((_product as IHse280).IsABLActive)
                    {
                        if (_product.IsAborted)
                        {
                            _product.AbortCalibrationRoutine();
                            return;
                        }
                        Thread.Sleep(100);
                    }
                }

            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of BedLevel Routine");
                _product.StopAll();
                _machine.Fire(MainTrigger.CriticalError);
            }

            ABLDone = true;

            _machine.Fire(MainTrigger.GoToStandby);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In BedLevel OnExit");

            if (!_task.IsCompleted)
            {
                _product.AbortCalibrationRoutine();
                ABLDone = false;
            }

            _product.StopAll();
        }
    }
}
