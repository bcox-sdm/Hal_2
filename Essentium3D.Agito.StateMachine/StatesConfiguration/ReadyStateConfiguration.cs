//using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using Essentium3D.Agito.Domain.Interfaces;

namespace Essentium3D.AgitoController.StatesConfiguration { 
    public class ReadyStateConfiguration : IStateConfiguration
    {

        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid
        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid




        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {

            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.READY)
                    //.SubstateOf(MainState.READY)
                    .Permit(MainTrigger.Home, MainState.HOMING)
                    .PermitIf(MainTrigger.Park, MainState.PARKING, () => _routine.PermitPark())
                    .PermitIf(MainTrigger.Run, MainState.RUNNING, () => _routine.PermitRunning())
                    //.PermitIf(MainTrigger.BedLevel,MainState.BED_LEVELING)
                    //.Permit(MainTrigger.DoorOpen, MainState.DOOR_OPEN)
                    .Permit(MainTrigger.JogVel, MainState.JOGGING_VEL)
                    .Permit(MainTrigger.JogDist, MainState.JOGGING_DIST)
                    .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnSetTemperature(double temp)
        {
            _routine.SetHozzleTargetTemp(temp);
        }
        private static void OnDisable()
        {
        }
        private static void OnEnable()
        {
        }
        private static void OnActivate()
        {
            Console.WriteLine("GoToReady Activated");
        }
        private static void OnEntry()
        {
            Console.WriteLine("GoToReady OnEntry");
            try
            {
                _routine.PrepareMachine();
            }
            catch (Exception ex)
            {
                Fire(MainTrigger.Abort);
            }

        }
        private static void OnDeactivate()
        {
        }
        private static void OnExit()
        {
        }
        public static void Fire(MainTrigger trigger)
        {
            _machine.Fire(trigger);
        }

    }
}
