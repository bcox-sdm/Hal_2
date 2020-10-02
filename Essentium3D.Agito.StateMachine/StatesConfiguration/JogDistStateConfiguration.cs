using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogDistStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        private static HSE_AxisID _axisId;
        private static Directions _direction;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> jogDistTrigger)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_DIST)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogDistTrigger, OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnEntry(Tuple<HSE_AxisID, Directions> jogCommand)
        {
            Logger.WriteLine("In JogDist OnEntry");

            _axisId = jogCommand.Item1;
            _direction = jogCommand.Item2;

            try
            {
                _product.Jog(_axisId, JogType.DISTANCE, _direction);
                //Wait for the messages to be received
                Thread.Sleep(50);
                //Start monitoring the routine
                StartCheckTask();
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogDist State OnEntry");
                Logger.WriteLine($"{ex}");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }

        }

        private static void OnActivate()
        {
            Logger.WriteLine("In JogDist OnActivate");
            try
            {
                StartCheckTask();
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogDist State OnActivate");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void StartCheckTask()
        {
            while (_product.IsJogging(_axisId))
            {
                Thread.Sleep(5);
            }

            _machine.Fire(MainTrigger.Halt);

            /*
             TimeSpan homingTimeOut = TimeSpan.FromSeconds(30);
            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => !_product.IsJogging(_axisId),
                homingTimeOut))
            {
                _product.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
                return;
            }
            _product.Halt();
            Logger.WriteLine($"Homing routine Timeout after: {homingTimeOut} seconds");
            _machine.Fire(MainTrigger.NonCriticalError);
            */
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In JogDist OnDeactivate");

            _product.Halt();
        }

        private static void OnExit()
        {
            Logger.WriteLine("In JogDist OnExit");

            _product.Halt();
        }

    }
}
