//using Essentium3D.Agito.PrintControllers;

using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Essentium3D.ModelLibrary;
using Stateless;
using System;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class ReadyStateConfiguration : IStateConfiguration
    {

        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {

            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .InternalTransition(MainTrigger.NonCriticalError, OnNonCriticalError)
                .OnEntryFrom(MainTrigger.NonCriticalError, OnNonCriticalError)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnNonCriticalError()
        {
            Logger.WriteLine("In Ready OnEntryFromNonCriticalError");
            
            try
            {
                _product.RecoverMachine();
                _product.CheckSystem();

                if (_product.IsPrinting)
                {
                    _product.StopCNC();
                }

                _product.HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;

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
            Logger.WriteLine("In Ready OnEntry");

            // load existing planarization plot
            if (_product.BedMapResults.BedMapResultsT0 != null)
            {
                foreach (double[] t in _product.BedMapResults.BedMapResultsT0)
                {
                    ((SingleHeadHSE) _product).BedMappingResults.Values.Add(new Point3D()
                    {
                        X = t[0],
                        Y = t[1],
                        Z = t[2]
                    });
                }

                ((SingleHeadHSE) _product).BedMappingResults.Edited = true;
            }

            try
            {
                foreach (IToolHeadHSE toolHead in _product.ToolHeads)
                {
                    toolHead.Heater.SetTemp(_product.UserParameters.ToolheadStandbyTemps[(int)toolHead.ID]);
                }
                _machine.Fire(MainTrigger.GoToStandby);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Ready OnExit");
        }
    }
}
