//using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Interfaces;
using System.Threading;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.AgitoController.StatesConfiguration { 
    public class ReadyStateConfiguration : IStateConfiguration
    {

        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid
        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {

            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.READY)
                //.SubstateOf(MainState.READY)
                .Permit(MainTrigger.Home, MainState.HOMING)
                .PermitIf(MainTrigger.Park, MainState.PARKING, () => _product.PermitPark())
                .PermitIf(MainTrigger.Run, MainState.RUNNING, () => true)
                .PermitIf(MainTrigger.Resume, MainState.RUNNING, () => _product.IsPrintPaused)
                .PermitIf(MainTrigger.BedLevel, MainState.BED_LEVELING)
                //.Permit(MainTrigger.DoorOpen, MainState.DOOR_OPEN)
                .Permit(MainTrigger.JogVel, MainState.JOGGING_VEL)
                .Permit(MainTrigger.JogDist, MainState.JOGGING_DIST)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .InternalTransition(MainTrigger.NonCriticalError, OnNonCriticalError)
                .OnEntryFrom(MainTrigger.NonCriticalError, OnNonCriticalError)
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnNonCriticalError()
        {
            Logger.WriteLine("In Ready OnEntryFromNonCriticalError");
            
            try
            {
                // We've been doing this during the connect stage, ask Jorge
                _product.RecoverMachine();
                _product.CheckSystem();
            }
            catch (Exception ex)
            {
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Ready OnEntry");
            
            try
            {
                // We've been doing this during the connect stage, ask Jorge
                _product.PrepareMachine();
                _product.CheckSystem();
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
            
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In Ready OnActivate");
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In Ready OnDeactivate");
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Ready OnExit");
        }
    }
}
