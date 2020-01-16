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
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            try
            {
                if (_routine.Connect())
                {
                    _routine.ResetAxes();

                    if (_routine.CheckFaults()) //if Error: UnderVoltage, Commutation, Etc.
                    {
                        //Notify Error to user
                        _machine.Fire(MainTrigger.TurnOff);
                    }

                    // TODO: Load Parameters to Axis
                    // _routine.DownloadConfiguration(); //This are modified on each session and they should be persistent for the next session
                    //          Software limits.
                    //          Homing values.

                    


                }
                else
                    _machine.Fire(MainTrigger.TurnOff);

                //{
                //    // TODO: Automatic Handling of KNOWN ERROR 
                //    // if x y under-voltage throw exception with fuse error
                //    // if all axes under-voltage throw exception estop press 
                //    // if known error is abort, if not is turning off
                //    //var errorList = JALOPYPrintController.ReadFaults();
                //    //if (errorList.Count == 0) {}
                //    _machine.Fire(MainTrigger.Abort);
                //}

                _machine.Fire(MainTrigger.GoToReady);

            }
            catch (Exception)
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
            




        }

    }
}