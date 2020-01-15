using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class ConnectStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.CONNECTING)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .OnEntry(() => OnEntry())
                .OnActivate(() => OnActivate())
                .OnDeactivate(() => OnDeactivate())
                .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            try
            {
                if (_routine.Connect())
                {
                    _routine.ResetAxes();
                    _machine.Fire(MainTrigger.GoToReady);
                }
                else
                    _machine.Fire(MainTrigger.TurnOff);
            }
            catch (Exception ex)
            {
                _machine.Fire(MainTrigger.TurnOff);
            }
        }

        private static void OnEntry()
        {

        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
            // TODO: Configure parameters
            // Software limits.
            // Homing values.
            // Bypass features.

            try
            {
                
                // JALOPYPrintController.AllCheckFaults();

                //{
                //    // TODO: Automatic Handling of KNOWN ERROR 
                //    // if x y undervoltage throw exception with fuse error
                //    // if all axes undervoltage throw exception estopres 
                //    // if known error is abort, if not is turning off

                //    //var errorList = JALOPYPrintController.ReadFaults();
                //    //if (errorList.Count == 0) {

                //    //}


                //    _machine.Fire(MainTrigger.Abort);
                //}

            }
            catch (Exception)
            {
                _machine.Fire(MainTrigger.Abort);
            }




        }

    }
}