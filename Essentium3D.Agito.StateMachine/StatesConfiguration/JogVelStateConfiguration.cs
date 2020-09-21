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

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static HSE_AxisID _axisId;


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
                .OnActivate(OnActivate)                                                 //.PermitReentry()
                .OnEntryFrom(jogVelTrigger, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            StartCheckTask();
        }

        //TODO Check with ITEXICO
        public static void StartCheckTask()
        {
            /*
            while (_product.IsJogging(_axisId))
            {
                Thread.Sleep(500);
            }
            _machine.Fire(MainTrigger.Halt);
            */

            do
                {
                    Thread.Sleep(1000);
                } while (_product.IsJogging(_axisId));
               
            
        }

        private static void OnEntry(Tuple<HSE_AxisID, Directions> jogCommand)
        {
            _axisId = jogCommand.Item1;
            _product.Jog(jogCommand.Item1, JogType.VELOCITY, jogCommand.Item2);
        }

        private static void OnExit()
        {
            _product.Halt();

        }

    }
}
