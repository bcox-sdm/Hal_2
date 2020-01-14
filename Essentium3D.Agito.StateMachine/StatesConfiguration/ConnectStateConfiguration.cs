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
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
            _machine = machine;
            _machine.Configure(MainState.CONNECT)
                    .Permit(MainTrigger.Ready, MainState.READY)
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .Permit(MainTrigger.Off, MainState.TURNING_OFF)
                        .OnEntry(() => OnEntry())
                        .OnActivate(() => OnActivate())
                        .OnDeactivate(() => OnDeactivate())
                        .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            try
            {
                if (_rutine.Connect())
                {
                    _rutine.ResetAxes();
                    _machine.Fire(MainTrigger.Ready);
                }
                else
                    _machine.Fire(MainTrigger.Off);
            }
            catch (Exception ex)
            {

                _machine.Fire(MainTrigger.Abort);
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