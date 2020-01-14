using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class ReadyStateConfiguration : IStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid
        // private static StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<>> _startJOGVEL; we need know the axesid




        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<double> _temperatureTrigger)
        {
            _rutine = rutines;
            _machine = machine;
            _machine.Configure(MainState.READY)
                    .Permit(MainTrigger.Home, MainState.HOMING)
                    .PermitIf(MainTrigger.Park, MainState.PARKING, () => _rutine.PermitPark()) //if IsHomed
                    .PermitIf(MainTrigger.Run, MainState.RUNNING, () => _rutine.PermitRunning()) // Is Betleveled
                                                                                                                        //.PermitIf(MainTrigger.BedLevel,MainState.BED_LEVELER)
                                                                                                                        //.Permit(MainTrigger.DoorOpen, MainState.DOOR_OPEN)
                    .Permit(MainTrigger.JogVel, MainState.JOG_VEL)
                    .Permit(MainTrigger.JogDist, MainState.JOG_DIST)
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .InternalTransition(MainTrigger.EnableH1, t => OnEnable())
                    .InternalTransition(MainTrigger.Hozzle, t => OnDisable())
                    .InternalTransition<double>(_temperatureTrigger, (temp, t) => OnSetTemperature(temp))
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnSetTemperature(double temp)
        {
            _rutine.SetHozzleTargetTemp(temp);
        }
        private static void OnDisable()
        {
        }
        private static void OnEnable()
        {
        }
        private static void OnActivate()
        {
            Console.WriteLine("Ready Activated");
        }
        private static void OnEntry()
        {
            Console.WriteLine("Ready OnEntry");
            try
            {
                _rutine.PrepareMachine();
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
