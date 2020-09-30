using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        private static HSE_AxisID _axisId;
        private static Directions _direction;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> jogVelTrigger)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_VEL)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogVelTrigger, OnEntry)
                .OnActivate(OnActivate)                                                 //.PermitReentry()
                .OnDeactivate(OnDeactivate)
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
                Thread.Sleep(500);
                //Start monitoring the routine
                //StartCheckTask();
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogVel State OnEntry");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In JogVel OnActivate");

            try
            {
                //StartCheckTask();
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogDist State OnEntry");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        //TODO Check with ITEXICO
        public static void StartCheckTask()
        {
            
            while (_product.IsJogging(_axisId))
            {
                Thread.Sleep(100);
            }

            _machine.Fire(MainTrigger.Halt);
            
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In JogVel OnDeactivate");

            _product.Halt();
        }

        private static void OnExit()
        {
            Logger.WriteLine("In JogVel OnExit");

            _product.Halt();
        }

    }
}
