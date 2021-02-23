using System;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration { 
    public class StandbyStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.STANDBY)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Home, MainState.HOMING)
                .PermitIf(MainTrigger.Park, MainState.PARKING, () =>true)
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
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnNonCriticalError()
        {
            Logger.WriteLine("In Ready OnEntryFromNonCriticalError");

            try
            {
                _product.RecoverMachine();
                _product.CheckSystem();
                _machine.Fire(MainTrigger.GoToStandby);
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
            
            try
            {
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnPrintDone()
        {
            Logger.WriteLine("In Standby OnPrintDone");
            ((SingleHeadHSE)_product).CloseGCodeStream();
            try
            {
                foreach (IToolHeadHSE toolHead in _product.ToolHeads)
                {
                    _product.ToolHeads[0].Heater.SetTemp(_product.UserParameters.StanbyTemp_H0);
                    _product.ToolHeads[1].Heater.SetTemp(_product.UserParameters.StanbyTemp_H1);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In Standby OnActivate");
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In Standby OnDeactivate");
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Standby OnExit");
        }
    }
}
