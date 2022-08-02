using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Stateless;
using System.Threading;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse280.Models;
using Essentium3D.Support.Extensions;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class RecoveryStateConfiguration : IStateConfiguration
    {

        private static IHse _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static Process.PrintProcess _printProcess;

        public static void Configure(IHse routines, StateMachine<MainState, MainTrigger> machine, Process.PrintProcess printProcess)
        {
            _product = routines;
            _machine = machine;
            _printProcess = printProcess;
            _machine.Configure(MainState.RECOVER)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .Permit(MainTrigger.Start, MainState.STARTED)
                .Ignore(MainTrigger.CriticalError)
                .Ignore(MainTrigger.Abort)
                .Ignore(MainTrigger.PrintDone)
                .Ignore(MainTrigger.Pause)
                .Ignore(MainTrigger.PauseDone)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }


        private static void OnEntry()
        {
            Logger.WriteLine("In Recovery OnEntry");

            _product.AbortAll();

            _printProcess.ResetDoorOpenTask();

            _product.SetPrintPaused(false);
            (_product as HSE280iBase)?.ResetProgress();
            ((HSE280iBase)_product).CloseGCodeStream();

            ((HSE280iBase)_product).GoodStateFlag = false;
        }

        private static void OnExit()
        {
            // Clear hozzle safety
            _product.ToolHeads.ForEach(t => t.HozzleSafetyRelayClose.SetState(true.ToDigitalState()));
            Thread.Sleep(100);
            _product.ToolHeads.ForEach(t => t.HozzleSafetyRelayClose.SetState(false.ToDigitalState()));

            // Recover
            _product.Recover();
            _product.ResetLatchedErrors();
            Thread.Sleep(500);
            Logger.WriteLine("In Recovery OnExit");
        }
    }
}


