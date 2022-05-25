using System;
using System.Threading;
using System.Threading.Tasks;

using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.Framework.ModelLibrary.Printer.Interface;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Hse280.Settings;
using Essentium3D.ModelLibrary.Printer.Client;

using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class StandbyStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static IIOBoardHandler _ioboard;
        private static PrintProcess _printProcess;

        private static double _prevBVTemp;
        private static Timer _bellowTimer;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine, PrintProcess printProcess, IIOBoardHandler ioboard)
        {
            _product = routines;
            _machine = machine;
            _printProcess = printProcess;
            _ioboard = ioboard;
            _machine.Configure(MainState.STANDBY)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Home, MainState.HOMING)
                .PermitIf(MainTrigger.Park, MainState.PARKING, () => true)
                .PermitIf(MainTrigger.ParkBellow, MainState.PARKING, () => true)
                .PermitIf(MainTrigger.Run, MainState.RUNNING, () => true)
                .PermitIf(MainTrigger.BedLevel, MainState.BED_LEVELING)
                .PermitIf(MainTrigger.BedMap, MainState.BED_MAPPING)
                .Permit(MainTrigger.JogVel, MainState.JOGGING_VEL)
                .Permit(MainTrigger.JogDist, MainState.JOGGING_DIST)
                .Permit(MainTrigger.DoorOpen, MainState.DOOR_OPEN)
                .Permit(MainTrigger.Resume, MainState.RUNNING)
                .OnEntry(OnEntry)
                .OnEntryFrom(MainTrigger.NonCriticalError, OnNonCriticalError)
                .OnEntryFrom(MainTrigger.PrintDone, OnPrintDone)
                .OnExit(OnExit);
        }

        private static void OnNonCriticalError()
        {
            Logger.WriteLine("In Ready OnEntryFromNonCriticalError");

            try
            {
                _product.Recover();
                _product.CheckSystem();
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Standby OnEntry");

            _prevBVTemp = 0;

            if (_product is IHse280)
            {
                _bellowTimer = new Timer(BellowTimerTask, null, (_product.UserSettings as UserSettings280).BellowParkTimer ?? 30000, (_product.UserSettings as UserSettings280).BellowParkTimer ?? 30000);
            }

            try
            {
                _product.ResetLatchedErrors();
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }

            ((HSE280iBase)_product).GoodStateFlag = true;
            _printProcess.ToJson();
        }

        private static void OnPrintDone()
        {
            Logger.WriteLine("In Standby OnPrintDone");
            ((HSE280iBase)_product).CloseGCodeStream();
            _product.TopoEnable = TopoStateHse.DisableHead;
            try
            {
                foreach (IToolHeadHSE toolHead in _product.ToolHeads)
                {
                    toolHead.Heater.SetTemp(_product.UserSettings.ToolheadStandbyTemps[(int)toolHead.ID]);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }

            ((HSE280iBase)_product).GoodStateFlag = true;
            _printProcess.ToJson();
        }

        private static void BellowTimerTask(object state)
        {
            if (_ioboard != null)
            {
                Logger.WriteLine("Bellows Timer");
                IOBoardStatus status = new IOBoardStatus();
                _ioboard.UpdateValues(ref status, (IPrinterStatus)_product.GetStatus());
                double currentBVTemp = status.IR1Temperature;
                bool irEnabled = status.IR1Enable;

                // Only trigger a park if we've done a full timer period at temp and enabled
                if (currentBVTemp > 150 && (Math.Abs(currentBVTemp - _prevBVTemp) < 10) && irEnabled)
                {
                    Logger.WriteLine($"Bellows Timer HOT {currentBVTemp} {_prevBVTemp}");
                    if (_machine.CanFire(MainTrigger.ParkBellow))
                    {
                        _machine.Fire(MainTrigger.ParkBellow);
                    }
                }

                _prevBVTemp = currentBVTemp;
            }
        }

        private static void OnExit()
        {
            if (_product is IHse280)
            {
                _bellowTimer?.Dispose();
            }

            Logger.WriteLine("In Standby OnExit");
        }
    }
}
