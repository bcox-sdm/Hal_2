using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading.Tasks;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.RUNNING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.PrintDone, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            try
            {
                _routine.StartCNC();
                StartCheckTask();
            }
            catch (Exception e)
            {
                Logger.WriteLine($"NonCriticalError: {e}");
                _machine.Fire(MainTrigger.NonCriticalError);
            }
           

        }

        public static void StartCheckTask()
        {
            while (_routine.IsPrinting)
            {
            }
            _machine.Fire(MainTrigger.PrintDone);

        }


        private static void OnEntry()
        {
            try
            {
                
            }
            catch (Exception e)
            {
                _machine.Fire(MainTrigger.NonCriticalError);
            }
           
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {

        }

    }
}
