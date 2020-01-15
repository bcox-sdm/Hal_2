using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class HomingStateConfiguration : IStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
            _machine = machine;
            _machine.Configure(MainState.HOMING)
                    .Permit(MainTrigger.End, MainState.TURNING_OFF)
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .Permit(MainTrigger.Ready, MainState.READY)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            Console.WriteLine("Homing Activated");
            try
            {
                _rutine.Home();
                _machine.Fire(MainTrigger.Ready);

            }
            catch (Exception)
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


        }
    }
}
