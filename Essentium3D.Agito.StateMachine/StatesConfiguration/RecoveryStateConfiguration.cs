using System.Linq;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using System.Threading;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class RecoveryStateConfiguration : IStateConfiguration
    {

        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static Process.PrintProcess _printProcess;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine, Process.PrintProcess printProcess)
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

            _product.IsPrintPaused = false;
            (_product as SingleHeadHSE)?.ResetProgress();
            ((SingleHeadHSE)_product).CloseGCodeStream();

            ((SingleHeadHSE)_product).GoodStateFlag = false;
        }

        private static void OnExit()
        {
            // Clear hozzle safety
            _product.ToolHeads.ForEach(t => t.HozzleSafetyRelayClose.Set(true));
            Thread.Sleep(100);
            _product.ToolHeads.ForEach(t => t.HozzleSafetyRelayClose.Set(false));

            // Recover
            _product.RecoverMachine();
            _product.ResetLatchedErrors();
            Thread.Sleep(500);
            Logger.WriteLine("In Recovery OnExit");
        }
    }
}


