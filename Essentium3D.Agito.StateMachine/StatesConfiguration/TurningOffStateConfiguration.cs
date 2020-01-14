using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class TurningOffStateConfiguration : IStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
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
            _rutine.TurningOff();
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
            //    _rutine.Disconect();
            //}
            //catch (Exception)
            //{
            //}
        }
    }
}
