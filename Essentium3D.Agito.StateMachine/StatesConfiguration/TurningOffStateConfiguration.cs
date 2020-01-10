using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class TurningOffStateConfiguration : IStateConfiguration
    {
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(StateMachine<MainState, MainTrigger> machine)
        {
            _machine = machine;
            _machine.Configure(MainState.TURNING_OFF)
                    .Permit(MainTrigger.Ready, MainState.OFF)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {

            Console.WriteLine($"Turning Off....");
            JALOPYPrintController.Instance.TurningOff();
            _machine.Fire(MainTrigger.Ready);


        }

        private static void OnEntry()
        {

        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {

            //Console.WriteLine("OFF activated");
            //try
            //{
            //    JALOPYPrintController.Instance.Disconect();
            //}
            //catch (Exception)
            //{
            //}
        }
    }
}
