using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;

using Stateless;

using System;
using System.Threading;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    class JogVelDoorOpenStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        private static HSE_AxisID _axisId;
        private static Directions _direction;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> jogVelTrigger)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_VEL_DOOR_OPEN)
                .SubstateOf(MainState.DOOR_OPEN)
                .Permit(MainTrigger.Halt, MainState.DOOR_OPEN)
                .Permit(MainTrigger.NonCriticalError, MainState.DOOR_OPEN) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogVelTrigger, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry(Tuple<HSE_AxisID, Directions> jogCommand)
        {
            Logger.WriteLine("In JogVel OnEntry");

            _axisId = jogCommand.Item1;
            _direction = jogCommand.Item2;

            try
            {
                _product.Jog(_axisId, JogType.VELOCITY, _direction);
                //Wait for the messages to be received
                Thread.Sleep(50);
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogVel State OnEntry");
                _product.StopAll();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In JogVel OnExit");

            _product.StopAll();
        }

    }
}
